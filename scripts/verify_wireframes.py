"""Exercise the running app in installed Chrome, retaining screenshots without credentials.

Requires Playwright and the two local demo account passwords in environment variables.
Only creates fictional review data in the local application database.
"""
from pathlib import Path
import json
import os
import sys
import time
from urllib.parse import urlparse

root = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(root / '.tools'))
from playwright.sync_api import sync_playwright

evidence = root / 'docs' / 'evidence' / 'wireframes'
evidence.mkdir(parents=True, exist_ok=True)
base = 'https://localhost:7034'
results = []

def check(label, condition):
    if not condition:
        raise AssertionError(label)
    results.append(label)
    print('PASS: ' + label, flush=True)

def capture(page, name):
    page.screenshot(path=str(evidence / f'{name}.png'), full_page=True)
    print('SCREENSHOT: ' + name, flush=True)

def login(page, email, password, role):
    page.goto(base + '/Account/Login?accountType=' + role)
    page.get_by_label('Email', exact=True).fill(email)
    page.get_by_label('Password', exact=True).fill(password)
    page.get_by_role('button', name='Log in', exact=True).click()
    page.wait_for_url('**/Notices' if role == 'Employee' else '**/Customer/Dashboard')

with sync_playwright() as p:
    browser = p.chromium.launch(executable_path=r'C:\Program Files\Google\Chrome\Application\chrome.exe', headless=True)
    employee = browser.new_context(ignore_https_errors=True, viewport={'width': 1440, 'height': 1000})
    page = employee.new_page()
    page.set_default_timeout(15000)
    page.set_default_navigation_timeout(15000)
    errors = []
    page.on('pageerror', lambda error: errors.append(str(error)))
    page.goto(base + '/Account/Login')
    capture(page, '01-login-desktop')
    page.get_by_role('button', name='Show', exact=True).click()
    check('Password visibility control works', page.locator('#Password').get_attribute('type') == 'text')
    page.set_viewport_size({'width': 390, 'height': 844})
    capture(page, '02-login-mobile')
    check('Mobile login has no horizontal overflow', page.evaluate('document.documentElement.scrollWidth <= innerWidth'))
    page.set_viewport_size({'width': 1440, 'height': 1000})
    login(page, 'employee.local@andtr.test', os.environ['ANDTR_EMPLOYEE_PASSWORD'], 'Employee')
    capture(page, '03-notice-workspace')
    page.goto(base + '/Notices?Layout=table')
    page.locator('input[name=Severities][value=High]').check()
    page.get_by_role('button', name='Apply filters', exact=True).click()
    check('Filter table applies severity selection', page.locator('tbody tr').count() >= 1 and 'High' in page.locator('tbody').inner_text())
    capture(page, '04-filter-table')
    page.get_by_role('button', name='High ×', exact=True).click()
    check('Filter chip removes selection', not page.locator('input[name=Severities][value=High]').is_checked())

    page.goto(base + '/Reviews/Create')
    title = 'Wireframe demonstration ' + time.strftime('%Y%m%d-%H%M%S')
    page.get_by_label('Review title', exact=True).fill(title)
    page.get_by_label('Description', exact=True).fill('Fictional notices used to verify the Group 06 wireframe workflow.')
    page.get_by_role('button', name='Create review', exact=True).click()
    page.wait_for_url('**/Reviews/Edit/*')
    review_id = page.url.rsplit('/', 1)[-1]
    for box in page.locator('.pick-row input[type=checkbox]:not([disabled])').all():
        box.check()
    count = page.locator('.pick-row input:checked').count()
    check('Live selected count matches checked notices', page.locator('[data-selection-count]').inner_text() == str(count))
    page.locator('[data-selection-button]').click()
    page.wait_for_url('**/Reviews/Edit/*')
    check('Multiple selected notices added to review', page.locator('.workspace-notice').count() == count)
    page.locator('[data-new-group]').click()
    page.locator('#new-group-name').fill('Battery review')
    page.get_by_role('button', name='Apply group', exact=True).click()
    page.locator('.workspace-row-controls select').first.select_option('High')
    page.get_by_role('button', name='Save review', exact=True).click()
    page.wait_for_url('**/Reviews/Edit/*')
    check('Group assignment persists after Save review', page.locator('.review-group[data-group="Battery review"]').count() == 1)
    capture(page, '05-review-workspace')
    page.set_viewport_size({'width': 390, 'height': 844})
    capture(page, '06-review-mobile')
    check('Mobile review workspace has no horizontal overflow', page.evaluate('document.documentElement.scrollWidth <= innerWidth'))
    page.set_viewport_size({'width': 1440, 'height': 1000})
    page.locator('.review-group[data-group="Battery review"] .analysis-link').first.click()
    page.get_by_label('Employee comment', exact=True).fill('Demonstration employee comment for the shared notice.')
    page.get_by_label('Analysis and finding', exact=True).fill('Demonstration analysis. This is fictional teaching data.')
    page.get_by_role('button', name='Save analysis', exact=True).click()
    page.wait_for_url('**/Reviews/Edit/*')
    page.goto(base + '/Notices?SelectedId=1')
    capture(page, '03-notice-workspace')
    page.goto(base + '/Sharing/Index/' + review_id)
    capture(page, '07-sharing-reports')
    page.locator('#smart-keyword').fill('pacemakr')
    page.locator('input[name=similar]').check()
    page.get_by_role('button', name='Search', exact=True).click()
    check('Smart search expands typo suggestions', 'Pacemaker' in page.locator('.smart-result').inner_text())
    for fmt in ['pdf', 'docx']:
        page.locator(f'input[name=format][value={fmt}]').check()
        with page.expect_download() as info:
            page.get_by_role('button', name='Generate report', exact=True).click()
        download = info.value
        download.save_as(str(evidence / ('browser-report.' + fmt)))
        check(f'{fmt.upper()} report download succeeds', (evidence / ('browser-report.' + fmt)).stat().st_size > 100)
    with page.expect_popup() as info:
        page.get_by_role('button', name='Preview report', exact=True).click()
    print('POPUP received', flush=True)
    preview = info.value
    preview.wait_for_load_state()
    check('Report preview opens selected findings', 'Report preview' in preview.title())
    preview.close()
    page.locator('#CustomerId').select_option(label='Local Demo Customer (customer.local@andtr.test)')
    print('Customer chosen', flush=True)
    page.get_by_role('button', name='Share with customer', exact=True).click()
    page.wait_for_url(lambda url: urlparse(url).path.startswith('/Feedback'))
    # Open the specific new share rather than any earlier demonstration review.
    page.locator('#finding').select_option(label=title + ' — Local Demo Customer')
    page.wait_for_url(lambda url: urlparse(url).path.startswith('/Feedback'))
    finding_id = page.locator('#finding').input_value()
    capture(page, '08-employee-feedback')
    customer = browser.new_context(ignore_https_errors=True, viewport={'width': 1440, 'height': 1000})
    customer_page = customer.new_page()
    customer_page.on('pageerror', lambda error: errors.append(str(error)))
    login(customer_page, 'customer.local@andtr.test', os.environ['ANDTR_CUSTOMER_PASSWORD'], 'Customer')
    customer_page.goto(base + '/Customer/Details/' + finding_id)
    customer_page.get_by_label('Add your comment', exact=True).fill('Customer demonstration feedback: please confirm the recommended action.')
    customer_page.get_by_role('button', name='Post comment', exact=True).click()
    customer_page.wait_for_url('**/Customer/Details/*')
    check('Customer comment persists on selected notice', 'Customer demonstration feedback' in customer_page.locator('.compact-comment').inner_text())
    capture(customer_page, '09-customer-findings')
    customer_page.set_viewport_size({'width': 390, 'height': 844})
    capture(customer_page, '10-customer-mobile')
    check('Mobile customer screen has no horizontal overflow', customer_page.evaluate('document.documentElement.scrollWidth <= innerWidth'))
    page.reload()
    page.get_by_label('Write a reply', exact=True).fill('Employee demonstration response: review the recommended action in the notice.')
    page.get_by_role('button', name='Post reply', exact=True).click()
    page.wait_for_url(lambda url: urlparse(url).path.startswith('/Feedback'))
    capture(page, '11-feedback-with-conversation')
    customer_page.reload()
    check('Employee response visible to the intended customer', 'Employee demonstration response' in customer_page.locator('.customer-detail').inner_text())
    check('No browser JavaScript errors', not errors)
    browser.close()

(evidence / 'browser-results.json').write_text(json.dumps({'passed': len(results), 'checks': results, 'review_id': review_id, 'finding_id': finding_id}, indent=2), encoding='utf-8')
print(json.dumps({'passed': len(results), 'screenshots': str(evidence), 'review_id': review_id, 'finding_id': finding_id}))
