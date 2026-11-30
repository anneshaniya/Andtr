
"use strict";
document.querySelector('[data-password-toggle]')?.addEventListener('click', e => {
    const input = document.getElementById('Password');
    const shown = input.type === 'password'; input.type = shown ? 'text' : 'password';
    e.currentTarget.textContent = shown ? 'Hide' : 'Show'; e.currentTarget.setAttribute('aria-pressed', String(shown));
});
document.querySelectorAll('[data-auto-submit]').forEach(el => el.addEventListener('change', () => el.form.requestSubmit()));
document.querySelectorAll('[data-remove-filter]').forEach(el => el.addEventListener('click', () => {
    const form = document.getElementById('notice-filters');
    [...form.elements].filter(input => input.name === el.dataset.removeFilter && input.value === el.dataset.filterValue).forEach(input => input.checked = false);
    form.requestSubmit();
}));
document.querySelectorAll('[data-filter-cards]').forEach(el => el.addEventListener('input', () => {
    document.querySelectorAll('.' + el.dataset.filterCards).forEach(card => card.hidden = !card.textContent.toLowerCase().includes(el.value.toLowerCase()));
}));
document.querySelector('[data-analysis-review]')?.addEventListener('change', e => {
    const option = e.target.selectedOptions[0];
    document.getElementById('EmployeeNote').value = option.dataset.note || '';
    document.getElementById('AnalysisFinding').value = option.dataset.analysis || '';
    document.getElementById('GroupName').value = option.dataset.group || '';
    document.getElementById('Priority').value = option.dataset.priority || 'Medium';
});
document.querySelectorAll('[data-selection-form]').forEach(form => {
    const update = () => {
        const boxes = [...form.querySelectorAll('input[type=checkbox][name=selectedIds], input[type=checkbox][name=SelectedIds]')];
        const count = boxes.filter(box => box.checked && !box.disabled).length;
        const label = form.querySelector('[data-selection-count]'); if (label) label.textContent = count;
        const button = form.querySelector('[data-selection-button]'); if (button) button.disabled = count === 0;
    }; form.addEventListener('change', update); update();
});
const workspace = document.getElementById('workspace-save');
const dirty = () => { const status = document.getElementById('workspace-save-status'); if (status) { status.textContent = 'Unsaved changes — select Save review to store your changes.'; status.classList.add('drop-feedback'); } if (workspace) workspace.dataset.dirty = 'true'; };
workspace?.addEventListener('input', dirty);
workspace?.addEventListener('change', dirty);
workspace?.addEventListener('submit', () => delete workspace.dataset.dirty);
document.querySelectorAll('[data-rename-group]').forEach(button => button.addEventListener('click', () => {
    const group = button.closest('[data-group]'); const oldName = group.dataset.group;
    const value = window.prompt('Rename group. Leave blank for Ungrouped.', oldName === 'Ungrouped' ? '' : oldName);
    if (value === null) return;
    if (value.trim().length > 100) { window.alert('Group names can contain up to 100 characters.'); return; }
    group.querySelectorAll('.group-input').forEach(input => input.value = value.trim());
    group.dataset.group = value.trim() || 'Ungrouped'; group.querySelector('[data-group-heading]').textContent = group.dataset.group; dirty();
}));
const dialog = document.getElementById('new-group-dialog');
document.querySelector('[data-new-group]')?.addEventListener('click', () => { dialog.showModal(); document.getElementById('new-group-name').focus(); });
dialog?.addEventListener('close', () => {
    if (dialog.returnValue !== 'apply') return;
    const name = document.getElementById('new-group-name').value.trim();
    const rowId = document.getElementById('new-group-row').value;
    const input = document.getElementById('group-' + rowId);
    if (!name || !input) return;
    const option = document.createElement('option'); option.value = name; document.getElementById('review-groups').append(option);
    input.value = name; input.focus(); dirty();
});
let dragging = null;
document.querySelectorAll('.workspace-notice[draggable]').forEach(row => {
    row.addEventListener('dragstart', e => { dragging = row; row.classList.add('dragging'); e.dataTransfer.setData('text/plain', row.dataset.rowId); e.dataTransfer.effectAllowed = 'move'; });
    row.addEventListener('dragend', () => { dragging = null; row.classList.remove('dragging'); document.querySelectorAll('.drag-target').forEach(group => group.classList.remove('drag-target')); });
});
document.querySelectorAll('.review-group[data-group]').forEach(group => {
    group.addEventListener('dragover', e => { if (!dragging || !document.querySelector('.segmented a.active[href*="organise=groups"]')) return; e.preventDefault(); group.classList.add('drag-target'); });
    group.addEventListener('dragleave', () => group.classList.remove('drag-target'));
    group.addEventListener('drop', e => { if (!dragging) return; e.preventDefault(); const input = dragging.querySelector('.group-input'); input.value = group.dataset.group === 'Ungrouped' ? '' : group.dataset.group; group.append(dragging); group.classList.remove('drag-target'); dirty(); });
});
document.querySelectorAll('[data-focus-reply]').forEach(button => button.addEventListener('click', () => { const input = document.getElementById('reply-body'); input.scrollIntoView({behavior:'smooth',block:'center'}); input.focus({preventScroll:true}); }));
document.querySelectorAll('[data-confirm]').forEach(form => form.addEventListener('submit', e => { if (!window.confirm(form.dataset.confirm)) e.preventDefault(); }));
document.querySelectorAll('[data-report-form]').forEach(form => form.addEventListener('submit', e => {
    const source = document.getElementById(form.dataset.sourceForm);
    form.querySelectorAll('[data-generated]').forEach(input => input.remove());
    const selected = [...source.querySelectorAll('input[name=SelectedIds]:checked')];
    const error = form.querySelector('[data-report-error]');
    if (!selected.length) { e.preventDefault(); error.textContent = 'Choose at least one notice for the report.'; return; }
    error.textContent = '';
    const ids = selected.map(input => input.value);
    for (const id of ids) { const input = document.createElement('input'); input.type='hidden'; input.name='selectedIds'; input.value=id; input.dataset.generated='true'; form.append(input); }
    // The report includes only comments explicitly ticked for the selected notices.
    const include = form.querySelector('input[type=checkbox][name=includeComments]');
    if (include.checked) {
        source.querySelectorAll('input[name=CommentIds]:checked').forEach(box => { if (!ids.includes(box.value)) return; const input = document.createElement('input'); input.type='hidden'; input.name='commentIds'; input.value=box.value; input.dataset.generated='true'; form.append(input); });
    }
    // Per-notice comment IDs, rather than a global flag, control content inclusion.
    form.querySelectorAll('input[name=includeComments]').forEach(input => { input.dataset.oldName=input.name; input.name=''; });
    const flag=document.createElement('input');flag.type='hidden';flag.name='includeComments';flag.value='false';flag.dataset.generated='true';form.append(flag);
    setTimeout(() => form.querySelectorAll('[data-old-name]').forEach(input => { input.name=input.dataset.oldName; delete input.dataset.oldName; }),0);
}));
document.querySelector('[data-print]')?.addEventListener('click', () => window.print());
// Registration guidance mirrors the server policy; Identity still validates every POST.
const registrationPassword = document.querySelector('[data-password-requirements]');
if (registrationPassword) {
    const confirmation = document.getElementById('ConfirmPassword');
    const rules = [...document.querySelectorAll('[data-password-rule]')];
    const updateRequirements = () => {
        const value = registrationPassword.value;
        const matches = {
            length: minimum => value.length >= minimum,
            maximum: maximum => value.length > 0 && value.length <= maximum,
            uppercase: () => /[A-Z]/.test(value),
            lowercase: () => /[a-z]/.test(value),
            digit: () => /[0-9]/.test(value),
            symbol: () => /[^A-Za-z0-9]/.test(value),
            match: () => value.length > 0 && confirmation.value === value
        };
        let satisfied = 0;
        rules.forEach(rule => {
            const valid = matches[rule.dataset.passwordRule](Number(rule.dataset.minimum || rule.dataset.maximum));
            rule.classList.toggle('requirement-met', valid);
            rule.querySelector('span').textContent = valid ? '✓' : '○';
            rule.dataset.satisfied = String(valid);
            if (valid) satisfied++;
        });
        document.getElementById('password-status').textContent = value.length === 0
            ? 'Requirements update as you type.'
            : satisfied === rules.length ? 'All password requirements are met.' : `${satisfied} of ${rules.length} password requirements met.`;
    };
    registrationPassword.addEventListener('input', updateRequirements);
    confirmation.addEventListener('input', updateRequirements);
    updateRequirements();
}

// Query the complete notice library while keeping the search field focused.
const noticeSearch = document.querySelector('[data-live-notice-search]');
if (noticeSearch) {
    const keyword = noticeSearch.querySelector('[name="Keyword"]');
    const results = document.getElementById('notice-results');
    const status = document.querySelector('[data-notice-search-status]');
    let timer;
    let request;
    let version = 0;
    const search = async () => {
        const currentVersion = ++version;
        request?.abort();
        request = new AbortController();
        const url = new URL(noticeSearch.action, window.location.href);
        url.search = new URLSearchParams(new FormData(noticeSearch)).toString();
        status.textContent = 'Searching notices�';
        results.setAttribute('aria-busy', 'true');
        try {
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok) throw new Error('Search failed');
            const page = new DOMParser().parseFromString(await response.text(), 'text/html');
            const updated = page.getElementById('notice-results');
            if (!updated) throw new Error('Search unavailable');
            if (currentVersion !== version) return;
            results.replaceChildren(...updated.childNodes);
            noticeSearch.querySelector('[data-notice-suggestions]')?.remove();
            const suggestions = page.querySelector('[data-notice-suggestions]');
            if (suggestions) noticeSearch.append(suggestions);
            history.replaceState(null, '', url);
            status.textContent = '';
        } catch (error) {
            if (error.name !== 'AbortError' && currentVersion === version)
                status.textContent = 'Unable to update notices. Select Search notices to try again.';
        } finally {
            if (currentVersion === version) results.removeAttribute('aria-busy');
        }
    };
    keyword.addEventListener('input', () => {
        clearTimeout(timer);
        ++version;
        request?.abort();
        timer = setTimeout(search, 250);
    });
    noticeSearch.addEventListener('submit', event => {
        event.preventDefault();
        clearTimeout(timer);
        search();
    });
}
