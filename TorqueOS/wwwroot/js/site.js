/**
 * TorqueOS - Core Client-side Scripts
 * Conformidade com Web Interface Guidelines (Acessibilidade, Focus States, ARIA)
 */

// ==========================================
// 🔔 Sistema de Notificações Toast Acessível
// ==========================================
function notificacao(titulo, mensagem, tipo = 'success') {
    let container = document.getElementById('notification-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'notification-container';
        container.className = 'fixed top-3 left-3 right-3 sm:left-auto sm:top-5 sm:right-5 flex flex-col gap-2 z-[9999] pointer-events-none';
        container.setAttribute('aria-live', 'polite');
        container.setAttribute('aria-atomic', 'false');
        document.body.appendChild(container);
    }

    const config = {
        success: {
            bg: 'bg-emerald-50 dark:bg-emerald-950/80',
            border: 'border-emerald-500',
            text: 'text-emerald-950 dark:text-emerald-100',
            iconColor: 'text-emerald-600 dark:text-emerald-400',
            role: 'status'
        },
        info: {
            bg: 'bg-sky-50 dark:bg-sky-950/80',
            border: 'border-sky-500',
            text: 'text-sky-950 dark:text-sky-100',
            iconColor: 'text-sky-600 dark:text-sky-400',
            role: 'status'
        },
        warning: {
            bg: 'bg-amber-50 dark:bg-amber-950/80',
            border: 'border-amber-500',
            text: 'text-amber-950 dark:text-amber-100',
            iconColor: 'text-amber-600 dark:text-amber-400',
            role: 'alert'
        },
        error: {
            bg: 'bg-rose-50 dark:bg-rose-950/80',
            border: 'border-rose-500',
            text: 'text-rose-950 dark:text-rose-100',
            iconColor: 'text-rose-600 dark:text-rose-400',
            role: 'alert'
        }
    };

    const style = config[tipo] || config.success;
    const id = "ntf-" + Math.random().toString(36).substr(2, 9);

    const toast = document.createElement('div');
    toast.id = id;
    toast.setAttribute('role', style.role);
    toast.className = `${style.bg} ${style.border} ${style.text} border-l-4 p-3 rounded-xl flex items-center shadow-lg border border-slate-200/50 dark:border-slate-800 transition duration-300 ease-out transform translate-x-full opacity-0 pointer-events-auto w-full sm:w-auto sm:min-w-[280px] max-w-md`;

    // Ícone SVG com aria-hidden
    const iconSvg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    iconSvg.setAttribute('viewBox', '0 0 24 24');
    iconSvg.setAttribute('fill', 'none');
    iconSvg.setAttribute('stroke', 'currentColor');
    iconSvg.setAttribute('aria-hidden', 'true');
    iconSvg.setAttribute('class', `h-5 w-5 flex-shrink-0 mr-2.5 ${style.iconColor}`);
    iconSvg.innerHTML = '<path d="M13 16h-1v-4h1m0-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" stroke-width="2" stroke-linejoin="round" stroke-linecap="round"/>';

    // Conteúdo de texto seguro (previne injeção XSS)
    const textContainer = document.createElement('div');
    textContainer.className = 'flex-1 pr-2';

    const titleEl = document.createElement('p');
    titleEl.className = 'text-xs font-bold uppercase tracking-wider';
    titleEl.textContent = titulo;

    const msgEl = document.createElement('p');
    msgEl.className = 'text-xs opacity-90 mt-0.5';
    msgEl.textContent = mensagem;

    textContainer.appendChild(titleEl);
    textContainer.appendChild(msgEl);

    // Botão de fechar acessível
    const closeBtn = document.createElement('button');
    closeBtn.type = 'button';
    closeBtn.setAttribute('aria-label', 'Fechar notificação');
    closeBtn.className = 'p-1 rounded-lg opacity-60 hover:opacity-100 hover:bg-black/5 dark:hover:bg-white/10 transition-opacity focus-visible:ring-2 focus-visible:ring-primary';
    closeBtn.innerHTML = `
        <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" aria-hidden="true">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
        </svg>
    `;
    closeBtn.onclick = () => closeNotify(id);

    toast.appendChild(iconSvg);
    toast.appendChild(textContainer);
    toast.appendChild(closeBtn);
    container.appendChild(toast);

    requestAnimationFrame(() => {
        toast.classList.remove('translate-x-full', 'opacity-0');
    });

    const autoTimer = setTimeout(() => closeNotify(id), 6000);
    toast.addEventListener('mouseenter', () => clearTimeout(autoTimer));
}

function closeNotify(id) {
    const el = document.getElementById(id);
    if (el) {
        el.classList.add('translate-x-full', 'opacity-0');
        setTimeout(() => el.remove(), 300);
    }
}

const notifcacaoSucesso = (msg) => notificacao("Sucesso", msg, "success");
const notificacaoErro = (msg) => notificacao("Erro", msg, "error");
const notificacaoInfo = (msg) => notificacao("Informação", msg, "info");
const notificaoAviso = (msg) => notificacao("Atenção", msg, "warning");
const notificacaoEspecial = (titulo, msg) => notificacao(titulo, msg, "info");

// ==========================================
// 📞 Máscaras de Entrada
// ==========================================
function mascaraTelefone(valor) {
    if (!valor) return "";
    valor = valor.replace(/\D/g, "");
    if (valor.length > 10) {
        return valor.replace(/^(\d{2})(\d{5})(\d{4})$/, "($1) $2-$3");
    }
    return valor.replace(/^(\d{2})(\d{4})(\d{0,4})$/, "($1) $2-$3").replace(/-$/, "");
}

function applyPhoneMask(input) {
    if (!input) return;
    input.value = mascaraTelefone(input.value);
}

function initPhoneMask(selector) {
    const inputs = document.querySelectorAll(selector);
    inputs.forEach(input => {
        applyPhoneMask(input);
        input.addEventListener('input', (e) => {
            e.target.value = mascaraTelefone(e.target.value);
        });
    });
}

// ==========================================
// 💰 Máscara e Formatador de Moeda (BRL)
// ==========================================
function formatarMoeda(valor) {
    if (valor === null || valor === undefined || valor === '') return '';
    let num = typeof valor === 'number' ? valor : parseFloat(String(valor).replace(/[^\d,-]/g, '').replace(',', '.'));
    if (isNaN(num)) return '';
    return num.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

function parseMoedaParaFloat(str) {
    if (str === null || str === undefined || str === '') return 0;
    if (typeof str === 'number') return isNaN(str) ? 0 : str;
    let clean = String(str).replace(/R\$/gi, '').replace(/[\s\u00A0]/g, '').trim();
    if (!clean) return 0;
    if (clean.includes('.') && clean.includes(',')) {
        if (clean.lastIndexOf(',') > clean.lastIndexOf('.')) {
            clean = clean.replace(/\./g, '').replace(',', '.');
        } else {
            clean = clean.replace(/,/g, '');
        }
    } else if (clean.includes(',')) {
        clean = clean.replace(',', '.');
    }
    clean = clean.replace(/[^\d.-]/g, '');
    let num = parseFloat(clean);
    return isNaN(num) ? 0 : num;
}

function aplicarMascaraMoedaInput(input) {
    if (!input) return;
    if (input.value && !input.value.startsWith('R$')) {
        let initialNum = parseMoedaParaFloat(input.value);
        if (!isNaN(initialNum) && initialNum > 0) {
            input.value = formatarMoeda(initialNum);
        }
    }

    input.addEventListener('input', function (e) {
        let raw = e.target.value.replace(/\D/g, '');
        if (!raw || parseInt(raw, 10) === 0) {
            e.target.value = '';
            return;
        }
        let num = (parseInt(raw, 10) / 100).toFixed(2);
        e.target.value = Number(num).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    });

    input.addEventListener('blur', function (e) {
        if (!e.target.value) return;
        let raw = e.target.value.replace(/\D/g, '');
        if (!raw || parseInt(raw, 10) === 0) {
            e.target.value = '';
            return;
        }
        let num = (parseInt(raw, 10) / 100).toFixed(2);
        e.target.value = Number(num).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    });
}

function initMoneyMask(selector) {
    const inputs = document.querySelectorAll(selector);
    inputs.forEach(input => aplicarMascaraMoedaInput(input));
}

// ==========================================
// 🪟 Gerenciador de Modais Acessível (Focus Trap & ESC)
// ==========================================
const _activeModalsStack = [];

function abrirModalAcessivel(modalId, initialFocusElementId = null) {
    const modal = document.getElementById(modalId);
    if (!modal) return;

    const previousActiveElement = document.activeElement;
    _activeModalsStack.push({ modalId, previousActiveElement });

    modal.setAttribute('role', 'dialog');
    modal.setAttribute('aria-modal', 'true');
    modal.classList.add('modal-overlay');
    modal.classList.remove('hidden');
    modal.classList.add('flex');

    // Foco inicial
    setTimeout(() => {
        if (initialFocusElementId) {
            const el = document.getElementById(initialFocusElementId);
            if (el) { el.focus(); return; }
        }
        const focusable = modal.querySelectorAll('button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])');
        if (focusable.length > 0) {
            focusable[0].focus();
        }
    }, 50);
}

function fecharModalAcessivel(modalId) {
    const modal = document.getElementById(modalId);
    if (!modal) return;

    modal.classList.add('hidden');
    modal.classList.remove('flex');

    const entryIdx = _activeModalsStack.findIndex(m => m.modalId === modalId);
    if (entryIdx !== -1) {
        const entry = _activeModalsStack.splice(entryIdx, 1)[0];
        if (entry.previousActiveElement && typeof entry.previousActiveElement.focus === 'function') {
            entry.previousActiveElement.focus();
        }
    }
}

// Ouvinte global para Tecla ESC e Focus Trap em modais abertos
document.addEventListener('keydown', function (e) {
    if (_activeModalsStack.length === 0) return;
    const topModalInfo = _activeModalsStack[_activeModalsStack.length - 1];
    const modal = document.getElementById(topModalInfo.modalId);
    if (!modal) return;

    if (e.key === 'Escape') {
        e.preventDefault();
        // Dispara fechamento
        if (topModalInfo.modalId === 'modalExclusaoGenerico' && typeof fecharModalExclusao === 'function') {
            fecharModalExclusao();
        } else if (topModalInfo.modalId === 'modalSucessoGenerico' && typeof fecharModalSucesso === 'function') {
            fecharModalSucesso();
        } else {
            fecharModalAcessivel(topModalInfo.modalId);
        }
        return;
    }

    if (e.key === 'Tab') {
        const focusable = Array.from(modal.querySelectorAll(
            'button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'
        )).filter(el => el.offsetParent !== null);

        if (focusable.length === 0) return;

        const first = focusable[0];
        const last = focusable[focusable.length - 1];

        if (e.shiftKey && document.activeElement === first) {
            e.preventDefault();
            last.focus();
        } else if (!e.shiftKey && document.activeElement === last) {
            e.preventDefault();
            first.focus();
        }
    }
});

// ==========================================
// 🔍 Autocomplete Personalizado Acessível
// ==========================================
function setupCustomSelect(inputId, hiddenId, listId, urlSearch, onSelectCallback = null) {
    const input = document.getElementById(inputId);
    const hidden = document.getElementById(hiddenId);
    const list = document.getElementById(listId);
    if (!input || !list) return;

    input.setAttribute('role', 'combobox');
    input.setAttribute('aria-autocomplete', 'list');
    input.setAttribute('aria-expanded', 'false');
    input.setAttribute('aria-controls', listId);
    list.setAttribute('role', 'listbox');

    let debounceTimer;
    let selectedIndex = -1;

    function closeList() {
        list.classList.add('hidden');
        input.setAttribute('aria-expanded', 'false');
        selectedIndex = -1;
    }

    function openList() {
        list.classList.remove('hidden');
        input.setAttribute('aria-expanded', 'true');
    }

    input.addEventListener('input', function () {
        const term = this.value;
        if (hidden) hidden.value = '';

        if (term.length < 2) {
            closeList();
            return;
        }

        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            let fetchUrl = typeof urlSearch === 'function' ? urlSearch(term) : (urlSearch + "?q=" + encodeURIComponent(term));
            if (!fetchUrl) return;

            fetch(fetchUrl)
                .then(res => res.json())
                .then(data => {
                    list.innerHTML = '';
                    selectedIndex = -1;
                    if (!data || data.length === 0) {
                        const emptyLi = document.createElement('li');
                        emptyLi.className = 'px-4 py-3 text-sm text-slate-500 italic';
                        emptyLi.textContent = 'Nenhum resultado encontrado';
                        list.appendChild(emptyLi);
                    } else {
                        data.forEach((item, index) => {
                            const li = document.createElement('li');
                            li.id = `${listId}-opt-${index}`;
                            li.setAttribute('role', 'option');
                            li.className = 'px-4 py-2.5 rounded-lg text-sm text-slate-700 dark:text-slate-200 hover:bg-primary/10 hover:text-primary cursor-pointer transition-colors';
                            li.textContent = item.descricao || item.nome;
                            li.onclick = () => {
                                input.value = li.textContent;
                                if (hidden) hidden.value = item.id || item.iD_Cliente || item.iD_Veiculo;
                                closeList();
                                if (onSelectCallback) onSelectCallback(item);
                            };
                            list.appendChild(li);
                        });
                    }
                    openList();
                })
                .catch(err => console.error(err));
        }, 300);
    });

    input.addEventListener('keydown', function (e) {
        const items = list.querySelectorAll('li[role="option"]');
        if (items.length === 0 || list.classList.contains('hidden')) return;

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            selectedIndex = (selectedIndex + 1) % items.length;
            updateActiveItem(items);
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            selectedIndex = (selectedIndex - 1 + items.length) % items.length;
            updateActiveItem(items);
        } else if (e.key === 'Enter') {
            if (selectedIndex >= 0 && items[selectedIndex]) {
                e.preventDefault();
                items[selectedIndex].click();
            }
        } else if (e.key === 'Escape') {
            closeList();
        }
    });

    function updateActiveItem(items) {
        items.forEach((item, idx) => {
            if (idx === selectedIndex) {
                item.classList.add('bg-primary/15', 'text-primary', 'font-semibold');
                item.scrollIntoView({ block: 'nearest' });
                input.setAttribute('aria-activedescendant', item.id);
            } else {
                item.classList.remove('bg-primary/15', 'text-primary', 'font-semibold');
            }
        });
    }

    document.addEventListener('click', function (e) {
        if (!input.contains(e.target) && !list.contains(e.target)) {
            closeList();
        }
    });
}

// ==========================================
// 📐 Selects Customizados Acessíveis
// ==========================================
function initCustomDropdowns(container = document) {
    const selects = container.querySelectorAll('select:not([data-customized])');
    selects.forEach(select => {
        if (select.closest('table') || select.closest('#gridContainer') || select.closest('.table-pagination') || select.classList.contains('native-select') || select.hasAttribute('data-native')) {
            return;
        }

        if (select.hasAttribute('data-customized')) return;
        select.setAttribute('data-customized', 'true');

        const wrapper = document.createElement('div');
        const isFull = select.classList.contains('w-full') || select.style.width === '100%';
        wrapper.className = 'custom-select-wrapper relative ' + (isFull ? 'w-full block' : 'inline-block');

        const currentOption = select.options[select.selectedIndex] || select.options[0];
        const placeholder = currentOption ? currentOption.text : 'Selecione…';

        const trigger = document.createElement('button');
        trigger.type = 'button';
        trigger.setAttribute('aria-haspopup', 'listbox');
        trigger.setAttribute('aria-expanded', 'false');
        trigger.className = 'custom-select-trigger w-full flex items-center justify-between gap-2 px-4 py-2.5 rounded-xl border border-slate-200 dark:border-slate-700 bg-slate-100/80 dark:bg-slate-800/50 text-slate-800 dark:text-slate-200 text-sm font-bold focus-visible:ring-2 focus-visible:ring-primary focus-visible:outline-none transition-all cursor-pointer select-none';

        if (select.disabled) {
            trigger.disabled = true;
            trigger.classList.add('opacity-60', 'cursor-not-allowed');
        }

        const labelSpan = document.createElement('span');
        labelSpan.className = 'custom-select-label truncate';
        labelSpan.textContent = placeholder;

        const arrowIcon = document.createElement('span');
        arrowIcon.className = 'material-symbols-outlined text-slate-400 text-lg transition-transform duration-200 pointer-events-none';
        arrowIcon.setAttribute('aria-hidden', 'true');
        arrowIcon.textContent = 'expand_more';

        trigger.appendChild(labelSpan);
        trigger.appendChild(arrowIcon);

        const menuList = document.createElement('ul');
        menuList.setAttribute('role', 'listbox');
        menuList.className = 'custom-select-menu hidden absolute left-0 right-0 z-[120] w-full min-w-[150px] bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl shadow-xl max-h-60 overflow-y-auto mt-1 p-1.5 space-y-0.5 text-sm';

        function populateOptions() {
            menuList.innerHTML = '';
            Array.from(select.options).forEach((opt, optIndex) => {
                const li = document.createElement('li');
                li.setAttribute('role', 'option');
                li.setAttribute('aria-selected', opt.selected ? 'true' : 'false');
                li.tabIndex = -1;
                const isSelected = opt.selected;
                li.className = 'px-3.5 py-2 rounded-lg cursor-pointer transition-colors flex items-center justify-between text-sm ' +
                    (isSelected
                        ? 'bg-primary/10 text-primary font-bold dark:bg-primary/20'
                        : 'text-slate-700 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-700');

                const textSpan = document.createElement('span');
                textSpan.className = 'truncate';
                textSpan.textContent = opt.text;
                li.appendChild(textSpan);

                if (isSelected) {
                    const checkIcon = document.createElement('span');
                    checkIcon.className = 'material-symbols-outlined text-sm text-primary ml-2';
                    checkIcon.setAttribute('aria-hidden', 'true');
                    checkIcon.textContent = 'check';
                    li.appendChild(checkIcon);
                }

                li.addEventListener('click', (e) => {
                    e.stopPropagation();
                    select.value = opt.value;
                    labelSpan.textContent = opt.text;
                    closeMenu();
                    populateOptions();

                    select.dispatchEvent(new Event('change', { bubbles: true }));
                    select.dispatchEvent(new Event('input', { bubbles: true }));
                    if (window.jQuery) {
                        $(select).trigger('change');
                    }
                });

                menuList.appendChild(li);
            });
        }

        function closeMenu() {
            menuList.classList.add('hidden');
            arrowIcon.classList.remove('rotate-180');
            trigger.setAttribute('aria-expanded', 'false');
        }

        function openMenu() {
            document.querySelectorAll('.custom-select-menu').forEach(m => m.classList.add('hidden'));
            document.querySelectorAll('.custom-select-trigger span.material-symbols-outlined').forEach(i => i.classList.remove('rotate-180'));
            populateOptions();
            menuList.classList.remove('hidden');
            arrowIcon.classList.add('rotate-180');
            trigger.setAttribute('aria-expanded', 'true');
        }

        populateOptions();

        select.style.display = 'none';
        select.parentNode.insertBefore(wrapper, select);
        wrapper.appendChild(trigger);
        wrapper.appendChild(menuList);
        wrapper.appendChild(select);

        trigger.addEventListener('click', (e) => {
            e.stopPropagation();
            if (trigger.disabled) return;
            const isOpen = !menuList.classList.contains('hidden');
            if (isOpen) closeMenu(); else openMenu();
        });

        trigger.addEventListener('keydown', (e) => {
            if (e.key === 'ArrowDown' || e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                openMenu();
            } else if (e.key === 'Escape') {
                closeMenu();
            }
        });

        function syncCustomDropdown() {
            const opt = select.options[select.selectedIndex] || select.options[0];
            labelSpan.textContent = opt ? opt.text : 'Selecione…';
            populateOptions();
        }

        select._syncCustomDropdown = syncCustomDropdown;

        select.addEventListener('change', syncCustomDropdown);
    });
}

window.refreshCustomDropdown = function (selectEl) {
    if (!selectEl) return;
    if (typeof selectEl._syncCustomDropdown === 'function') {
        selectEl._syncCustomDropdown();
    }
};

document.addEventListener('click', (e) => {
    if (!e.target.closest('.custom-select-wrapper')) {
        document.querySelectorAll('.custom-select-menu').forEach(m => m.classList.add('hidden'));
        document.querySelectorAll('.custom-select-trigger span.material-symbols-outlined').forEach(i => i.classList.remove('rotate-180'));
        document.querySelectorAll('.custom-select-trigger').forEach(t => t.setAttribute('aria-expanded', 'false'));
    }
});

// ==========================================
// 🌓 Gerenciamento de Tema Unificado
// ==========================================
function initTheme() {
    const savedTheme = localStorage.getItem('torqueos-theme');

    if (savedTheme === 'dark') {
        document.documentElement.classList.add('dark');
        updateThemeToggleUI(true);
    } else {
        document.documentElement.classList.remove('dark');
        updateThemeToggleUI(false);
    }

    const buttons = document.querySelectorAll('#theme-toggle, [data-theme-toggle]');
    buttons.forEach(btn => {
        if (!btn.dataset.bound) {
            btn.dataset.bound = 'true';
            btn.addEventListener('click', toggleTheme);
        }
    });
}

function toggleTheme() {
    const isCurrentlyDark = document.documentElement.classList.contains('dark');
    const newIsDark = !isCurrentlyDark;

    if (newIsDark) {
        document.documentElement.classList.add('dark');
        localStorage.setItem('torqueos-theme', 'dark');
    } else {
        document.documentElement.classList.remove('dark');
        localStorage.setItem('torqueos-theme', 'light');
    }

    updateThemeToggleUI(newIsDark);
}

function updateThemeToggleUI(isDark) {
    const buttons = document.querySelectorAll('#theme-toggle, [data-theme-toggle]');
    const label = isDark ? 'Mudar para modo claro' : 'Mudar para modo escuro';
    buttons.forEach(btn => {
        btn.setAttribute('aria-label', label);
        btn.setAttribute('title', label);
    });
}

// ==========================================
// 📱 Menu Mobile da Conta (Top Bar)
// ==========================================
function initMobileAccountMenu() {
    const btn = document.getElementById('mobile-account-menu-btn');
    const menu = document.getElementById('mobile-account-menu');
    if (!btn || !menu || btn.dataset.bound) return;

    btn.dataset.bound = 'true';

    function closeMenu() {
        menu.classList.add('hidden');
        btn.setAttribute('aria-expanded', 'false');
    }

    btn.addEventListener('click', (e) => {
        e.stopPropagation();
        const isOpen = !menu.classList.contains('hidden');
        if (isOpen) {
            closeMenu();
        } else {
            menu.classList.remove('hidden');
            btn.setAttribute('aria-expanded', 'true');
        }
    });

    document.addEventListener('click', (e) => {
        if (!menu.contains(e.target) && !btn.contains(e.target)) {
            closeMenu();
        }
    });

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && !menu.classList.contains('hidden')) {
            closeMenu();
            btn.focus();
        }
    });
}

// ==========================================
// ⬅️ Navegação de Retorno (Voltar à Tela Anterior)
// ==========================================
window.voltarPaginaAnterior = function (event, fallbackUrl) {
    if (event) {
        if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey || event.button !== 0) {
            return true;
        }
        event.preventDefault();
    }

    try {
        const ref = document.referrer;
        if (ref) {
            const refUrl = new URL(ref, window.location.origin);
            if (refUrl.origin === window.location.origin && refUrl.href !== window.location.href && window.history.length > 1) {
                window.history.back();
                return false;
            }
        }
    } catch (e) {
        // Segue para o fallback abaixo
    }

    if (fallbackUrl) {
        window.location.href = fallbackUrl;
    } else if (window.history.length > 1) {
        window.history.back();
    } else {
        window.location.href = '/Home';
    }
    return false;
};

// ==========================================
// ⏳ Loading Global em Botões & Skeleton Loaders
// ==========================================
const _TORQUE_BTN_SPINNER = '<svg class="animate-spin h-4 w-4 shrink-0" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path></svg>';

window.setButtonLoading = function (btn, isLoading, loadingText = null) {
    if (!btn || btn.tagName !== 'BUTTON') return;
    // Ignora botões que já possuem seu próprio #spinner interno gerenciado manualmente
    if (btn.querySelector('#spinner')) return;

    if (isLoading) {
        if (btn.dataset.loadingActive === 'true') return;
        btn.dataset.loadingActive = 'true';
        btn.dataset.originalHtml = btn.innerHTML;
        btn.dataset.originalWidth = btn.style.minWidth || '';
        const rect = btn.getBoundingClientRect();
        if (rect.width > 0) btn.style.minWidth = `${Math.ceil(rect.width)}px`;

        const text = loadingText || btn.dataset.loadingText || 'Processando…';
        btn.disabled = true;
        btn.setAttribute('aria-busy', 'true');
        btn.classList.add('opacity-80', 'cursor-wait');
        btn.innerHTML = `<span class="inline-flex items-center justify-center gap-2">${_TORQUE_BTN_SPINNER}<span>${text}</span></span>`;
    } else {
        if (btn.dataset.loadingActive !== 'true') return;
        btn.disabled = false;
        btn.removeAttribute('aria-busy');
        btn.classList.remove('opacity-80', 'cursor-wait');
        btn.style.minWidth = btn.dataset.originalWidth || '';
        if (btn.dataset.originalHtml !== undefined) {
            btn.innerHTML = btn.dataset.originalHtml;
        }
        delete btn.dataset.loadingActive;
    }
};

(function initGlobalButtonLoading() {
    let lastActionBtn = null;
    let lastActionAt = 0;

    function registerActionButton(btn) {
        if (!btn || btn.tagName !== 'BUTTON' || btn.dataset.noAutoLoading === 'true') return;
        if (btn.closest('.sidebar-rail') && btn.type !== 'submit') return;
        lastActionBtn = btn;
        lastActionAt = Date.now();
    }

    document.addEventListener('click', function (e) {
        const btn = e.target.closest('button');
        if (btn) registerActionButton(btn);
    }, true);

    document.addEventListener('submit', function (e) {
        const form = e.target;
        if (!form || form.dataset.noAutoLoading === 'true') return;
        const btn = e.submitter || form.querySelector('button[type="submit"]');
        if (btn) registerActionButton(btn);

        // Formulários nativos (não interceptados via preventDefault)
        if (!e.defaultPrevented && btn) {
            window.setButtonLoading(btn, true, btn.dataset.loadingText || 'Enviando…');
        }
    }, false);

    // Intercepta fetch de escrita (POST/PUT/DELETE) para aplicar loading automático no botão acionador
    const currentFetch = window.fetch;
    window.fetch = function (input, init) {
        const method = ((init && init.method) || 'GET').toUpperCase();
        let trackedBtn = null;

        if (!/^(GET|HEAD|OPTIONS|TRACE)$/.test(method) && lastActionBtn && (Date.now() - lastActionAt) < 500) {
            if (document.body.contains(lastActionBtn) && !lastActionBtn.disabled && lastActionBtn.dataset.loadingActive !== 'true') {
                trackedBtn = lastActionBtn;
                lastActionBtn = null;
                window.setButtonLoading(trackedBtn, true);
            }
        }

        const promise = currentFetch.apply(this, arguments);
        if (trackedBtn) {
            promise.finally(() => window.setButtonLoading(trackedBtn, false));
        }
        return promise;
    };

    window.addEventListener('pageshow', function (event) {
        if (event.persisted) {
            document.querySelectorAll('button[data-loading-active="true"]').forEach(btn => {
                window.setButtonLoading(btn, false);
            });
        }
    });
})();

window.renderTableSkeleton = function (cols = 5, rows = 5) {
    const mobileCards = Array.from({ length: Math.min(rows, 4) }).map(() => `
        <div class="p-4 flex flex-col gap-3">
            <div class="flex items-center justify-between gap-3">
                <div class="space-y-2 flex-1">
                    <div class="skeleton-shimmer h-3.5 w-24"></div>
                    <div class="skeleton-shimmer h-4 w-3/4"></div>
                </div>
                <div class="skeleton-shimmer h-6 w-16 rounded-full"></div>
            </div>
            <div class="flex items-center justify-between pt-2 border-t border-slate-100 dark:border-slate-800">
                <div class="skeleton-shimmer h-4 w-28"></div>
                <div class="flex gap-1.5">
                    <div class="skeleton-shimmer h-8 w-8 rounded-full"></div>
                    <div class="skeleton-shimmer h-8 w-8 rounded-full"></div>
                </div>
            </div>
        </div>
    `).join('');

    const headerCells = Array.from({ length: cols }).map((_, idx) =>
        `<th class="p-4"><div class="skeleton-shimmer h-3 ${idx === cols - 1 ? 'w-14 mx-auto' : 'w-20'}"></div></th>`
    ).join('');

    const bodyRows = Array.from({ length: rows }).map((_, rIdx) => {
        const widths = ['w-24', 'w-40', 'w-28', 'w-20', 'w-24', 'w-20', 'w-16', 'w-20'];
        const cells = Array.from({ length: cols }).map((__, cIdx) => {
            const w = widths[(cIdx + rIdx) % widths.length];
            return `<td class="p-4"><div class="skeleton-shimmer h-4 ${cIdx === cols - 1 ? 'w-20 mx-auto' : w}"></div></td>`;
        }).join('');
        return `<tr>${cells}</tr>`;
    }).join('');

    return `
        <div role="status" aria-label="Carregando registros…" class="bg-light-surface-container-lowest dark:bg-dark-surface-container rounded-xl border border-light-outline-variant/40 dark:border-dark-outline-variant shadow-[0_10px_30px_-10px_rgba(16,29,40,0.06)] overflow-hidden">
            <div class="md:hidden divide-y divide-slate-200 dark:divide-slate-800">${mobileCards}</div>
            <div class="hidden md:block overflow-x-auto">
                <table class="w-full text-left border-collapse">
                    <thead class="bg-slate-50 dark:bg-slate-800/50 border-b border-slate-200 dark:border-slate-800">
                        <tr>${headerCells}</tr>
                    </thead>
                    <tbody class="divide-y divide-slate-200 dark:divide-slate-800">${bodyRows}</tbody>
                </table>
            </div>
        </div>`;
};

window.renderListSkeleton = function (rows = 4) {
    return Array.from({ length: rows }).map(() => `
        <div class="p-3.5 rounded-xl border border-slate-200/80 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/40 flex items-center justify-between gap-3">
            <div class="space-y-2 flex-1">
                <div class="skeleton-shimmer h-4 w-48"></div>
                <div class="skeleton-shimmer h-3 w-32"></div>
            </div>
            <div class="flex items-center gap-2 shrink-0">
                <div class="skeleton-shimmer h-6 w-20"></div>
                <div class="skeleton-shimmer h-9 w-20 rounded-lg"></div>
            </div>
        </div>
    `).join('');
};

// Inicialização
function initApp() {
    initTheme();
    initMobileAccountMenu();
    initCustomDropdowns();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initApp);
} else {
    initApp();
}
