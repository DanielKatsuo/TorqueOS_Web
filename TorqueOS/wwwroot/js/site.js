function notificacao(titulo, mensagem, tipo = 'success') {
    let container = document.getElementById('notification-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'notification-container';
        container.className = 'fixed top-5 right-5 flex flex-col gap-2 z-[100] pointer-events-none';
        document.body.appendChild(container);
    }

    // Configurações de estilos baseadas no seu HTML
    const config = {
        success: {
            bg: 'bg-green-100 dark:bg-green-900',
            border: 'border-green-500 dark:border-green-700',
            text: 'text-green-900 dark:text-green-100',
            icon: 'text-green-600'
        },
        info: {
            bg: 'bg-blue-100 dark:bg-blue-900',
            border: 'border-blue-500 dark:border-blue-700',
            text: 'text-blue-900 dark:text-blue-100',
            icon: 'text-blue-600'
        },
        warning: {
            bg: 'bg-yellow-100 dark:bg-yellow-900',
            border: 'border-yellow-500 dark:border-yellow-700',
            text: 'text-yellow-900 dark:text-yellow-100',
            icon: 'text-yellow-600'
        },
        error: {
            bg: 'bg-red-100 dark:bg-red-900',
            border: 'border-red-500 dark:border-red-700',
            text: 'text-red-900 dark:text-red-100',
            icon: 'text-red-600'
        }
    };

    const style = config[tipo] || config.success;
    const id = "ntf-" + Math.random().toString(36).substr(2, 9);

    const html = `
        <div id="${id}" role="alert" 
             class="${style.bg} ${style.border} ${style.text} border-l-4 p-2 rounded-lg flex items-center shadow-lg 
                    transition duration-300 ease-in-out transform translate-x-full opacity-0 pointer-events-auto
                    hover:scale-105 min-w-[250px]">
            <svg stroke="currentColor" viewBox="0 0 24 24" fill="none" class="h-5 w-5 flex-shrink-0 mr-2 ${style.icon}" xmlns="http://www.w3.org/2000/svg">
                <path d="M13 16h-1v-4h1m0-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" stroke-width="2" stroke-linejoin="round" stroke-linecap="round"></path>
            </svg>
            <div class="flex-1 pr-2">
                <p class="text-xs font-bold uppercase">${titulo}</p>
                <p class="text-[11px] opacity-90">${mensagem}</p>
            </div>
            <button onclick="closeNotify('${id}')" class="text-current opacity-50 hover:opacity-100 transition-opacity">
                <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
                </svg>
            </button>
        </div>
    `;

    container.insertAdjacentHTML('beforeend', html);

    const el = document.getElementById(id);
    setTimeout(() => el.classList.remove('translate-x-full', 'opacity-0'), 10);
    setTimeout(() => closeNotify(id), 6000);
}

function closeNotify(id) {
    const el = document.getElementById(id);
    if (el) {
        el.classList.add('translate-x-full', 'opacity-0');
        setTimeout(() => el.remove(), 500);
    }
}


// 1. Sucesso
const notifcacaoSucesso = (msg) => notificacao("Sucesso", msg, "success");
// 2. Erro
const notificacaoErro = (msg) => notificacao("Erro", msg, "error");
// 3. Informação
const notificacaoInfo = (msg) => notificacao("Informação", msg, "info");
// 4. Aviso
const notificaoAviso = (msg) => notificacao("Atenção", msg, "warning");
// 5. Personalizado (Exemplo: Especial/Sistema)
const notificacaoEspecial = (titulo, msg) => notificacao(titulo, msg, "info");

function mascaraTelefone(valor) {
    valor = valor.replace(/\D/g, "");
    valor = valor.replace(/^(\d{2})(\d)/g, "($1) $2");
    valor = valor.replace(/(\d)(\d{4})$/, "$1-$2");
    return valor;
}

function applyPhoneMask(input) {
    input.value = mascaraTelefone(input.value);
}

function initPhoneMask(selector) {
    const inputs = document.querySelectorAll(selector);
    inputs.forEach(input => {
        applyPhoneMask(input); // Apply on load
        input.addEventListener('input', (e) => {
            e.target.value = mascaraTelefone(e.target.value);
        });
    });
}

// ==========================================
// 💰 Máscara e Formatador de Moeda (R$ 0,00)
// ==========================================
function formatarMoeda(valor) {
    if (valor === null || valor === undefined || valor === '') return '';
    let num = typeof valor === 'number' ? valor : parseFloat(String(valor).replace(/[^\d,-]/g, '').replace(',', '.'));
    if (isNaN(num)) return '';
    return 'R$ ' + num.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function parseMoedaParaFloat(str) {
    if (str === null || str === undefined || str === '') return 0;
    if (typeof str === 'number') return str;
    let clean = String(str).replace(/[^\d,-]/g, '').replace(',', '.');
    let num = parseFloat(clean);
    return isNaN(num) ? 0 : num;
}

function aplicarMascaraMoedaInput(input) {
    if (!input) return;
    
    // Se o valor inicial já for um número (ex: 20 ou 20.5 ou 20,00), formata corretamente
    if (input.value && !input.value.startsWith('R$')) {
        let clean = input.value.replace(/\./g, '').replace(',', '.');
        let initialNum = parseFloat(clean);
        if (!isNaN(initialNum)) {
            input.value = formatarMoeda(initialNum);
        }
    }

    input.addEventListener('input', function (e) {
        let raw = e.target.value.replace(/\D/g, '');
        if (!raw) {
            e.target.value = '';
            return;
        }
        let num = (parseInt(raw, 10) / 100).toFixed(2);
        e.target.value = 'R$ ' + Number(num).toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    });

    input.addEventListener('blur', function (e) {
        if (!e.target.value || e.target.value === 'R$ 0,00') return;
        let raw = e.target.value.replace(/\D/g, '');
        if (raw) {
            let num = (parseInt(raw, 10) / 100).toFixed(2);
            e.target.value = 'R$ ' + Number(num).toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }
    });
}

function initMoneyMask(selector) {
    const inputs = document.querySelectorAll(selector);
    inputs.forEach(input => {
        aplicarMascaraMoedaInput(input);
    });
}

// ==========================================
// 🔍 Autocomplete Personalizado (Estilo Imagem 2)
// ==========================================
function setupCustomSelect(inputId, hiddenId, listId, urlSearch, onSelectCallback = null) {
    const input = document.getElementById(inputId);
    const hidden = document.getElementById(hiddenId);
    const list = document.getElementById(listId);
    if (!input || !list) return;

    let debounceTimer;

    input.addEventListener('input', function() {
        const term = this.value;
        if (hidden) hidden.value = '';

        if(term.length < 2) {
            list.classList.add('hidden');
            return;
        }

        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            let fetchUrl = urlSearch;
            if (typeof urlSearch === 'function') {
                fetchUrl = urlSearch(term);
                if (!fetchUrl) return;
            } else {
                fetchUrl = urlSearch + "?q=" + encodeURIComponent(term);
            }

            fetch(fetchUrl)
                .then(res => res.json())
                .then(data => {
                    list.innerHTML = '';
                    if(!data || data.length === 0) {
                        list.innerHTML = '<li class="px-4 py-3 text-sm text-slate-500">Nenhum resultado encontrado</li>';
                    } else {
                        data.forEach(item => {
                            const li = document.createElement('li');
                            li.className = 'px-4 py-2.5 rounded-lg text-sm text-slate-700 dark:text-slate-200 hover:bg-slate-100 dark:hover:bg-slate-700 cursor-pointer transition-colors';
                            li.textContent = item.descricao || item.nome;
                            li.onclick = () => {
                                input.value = li.textContent;
                                if (hidden) hidden.value = item.id || item.iD_Cliente || item.iD_Veiculo;
                                list.classList.add('hidden');
                                if(onSelectCallback) onSelectCallback(item);
                            };
                            list.appendChild(li);
                        });
                    }
                    list.classList.remove('hidden');
                })
                .catch(err => console.error(err));
        }, 300);
    });

    document.addEventListener('click', function(e) {
        if(!input.contains(e.target) && !list.contains(e.target)) {
            list.classList.add('hidden');
        }
    });
}

function initCustomDropdowns(container = document) {
    const selects = container.querySelectorAll('select:not([data-customized])');
    selects.forEach(select => {
        // Dropdowns das tabelas (como status inline e linhas por página) permanecem iguais/nativos
        if (select.closest('table') || select.closest('#gridContainer') || select.closest('.table-pagination') || select.classList.contains('native-select') || select.hasAttribute('data-native')) {
            return;
        }

        if (select.hasAttribute('data-customized')) return;
        select.setAttribute('data-customized', 'true');

        // Cria o wrapper customizado
        const wrapper = document.createElement('div');
        const isFull = select.classList.contains('w-full') || select.style.width === '100%';
        wrapper.className = 'custom-select-wrapper relative ' + (isFull ? 'w-full block' : 'inline-block');

        // Obtém opção selecionada
        const currentOption = select.options[select.selectedIndex] || select.options[0];
        const placeholder = currentOption ? currentOption.text : 'Selecione...';

        // Botão Gatilho (Trigger)
        const trigger = document.createElement('button');
        trigger.type = 'button';
        trigger.className = 'custom-select-trigger w-full flex items-center justify-between gap-2 px-4 py-2.5 rounded-xl border border-slate-200 dark:border-slate-700 bg-slate-100/80 dark:bg-slate-800/50 text-slate-800 dark:text-slate-200 text-sm font-bold focus:ring-2 focus:ring-primary focus:border-primary outline-none transition-all cursor-pointer select-none';
        
        if (select.disabled) {
            trigger.disabled = true;
            trigger.classList.add('opacity-60', 'cursor-not-allowed');
        }

        const labelSpan = document.createElement('span');
        labelSpan.className = 'custom-select-label truncate';
        labelSpan.textContent = placeholder;

        const arrowIcon = document.createElement('span');
        arrowIcon.className = 'material-symbols-outlined text-slate-400 text-lg transition-transform duration-200 pointer-events-none';
        arrowIcon.textContent = 'expand_more';

        trigger.appendChild(labelSpan);
        trigger.appendChild(arrowIcon);

        // Lista Flutuante (Menu)
        const menuList = document.createElement('ul');
        menuList.className = 'custom-select-menu hidden absolute left-0 right-0 z-[120] w-full min-w-[150px] bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl shadow-xl max-h-60 overflow-y-auto mt-1 p-1.5 space-y-0.5 text-sm';

        function populateOptions() {
            menuList.innerHTML = '';
            Array.from(select.options).forEach((opt) => {
                const li = document.createElement('li');
                const isSelected = opt.selected;
                li.className = 'px-3.5 py-2 rounded-lg cursor-pointer transition-colors flex items-center justify-between text-sm ' + 
                    (isSelected 
                        ? 'bg-primary/10 text-primary font-bold dark:bg-primary/20' 
                        : 'text-slate-700 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-700');
                
                li.innerHTML = `<span class="truncate">${opt.text}</span>` + (isSelected ? `<span class="material-symbols-outlined text-sm text-primary ml-2">check</span>` : '');
                
                li.addEventListener('click', (e) => {
                    e.stopPropagation();
                    select.value = opt.value;
                    labelSpan.textContent = opt.text;
                    menuList.classList.add('hidden');
                    arrowIcon.classList.remove('rotate-180');
                    populateOptions();

                    // Dispara evento de mudança nativo e jQuery
                    select.dispatchEvent(new Event('change', { bubbles: true }));
                    select.dispatchEvent(new Event('input', { bubbles: true }));
                    if (window.jQuery) {
                        $(select).trigger('change');
                    }
                });

                menuList.appendChild(li);
            });
        }

        populateOptions();

        // Esconde o select nativo mas mantém no DOM
        select.style.display = 'none';
        select.parentNode.insertBefore(wrapper, select);
        wrapper.appendChild(trigger);
        wrapper.appendChild(menuList);
        wrapper.appendChild(select);

        // Evento de abertura/fechamento
        trigger.addEventListener('click', (e) => {
            e.stopPropagation();
            if (trigger.disabled) return;

            const isOpen = !menuList.classList.contains('hidden');
            
            // Fecha outros dropdowns abertos
            document.querySelectorAll('.custom-select-menu').forEach(m => m.classList.add('hidden'));
            document.querySelectorAll('.custom-select-trigger span.material-symbols-outlined').forEach(i => i.classList.remove('rotate-180'));

            if (!isOpen) {
                populateOptions();
                menuList.classList.remove('hidden');
                arrowIcon.classList.add('rotate-180');
            }
        });

        select.addEventListener('change', () => {
            const opt = select.options[select.selectedIndex];
            if (opt) {
                labelSpan.textContent = opt.text;
                populateOptions();
            }
        });
    });
}

// Fecha dropdowns ao clicar fora
document.addEventListener('click', (e) => {
    if (!e.target.closest('.custom-select-wrapper')) {
        document.querySelectorAll('.custom-select-menu').forEach(m => m.classList.add('hidden'));
        document.querySelectorAll('.custom-select-trigger span.material-symbols-outlined').forEach(i => i.classList.remove('rotate-180'));
    }
});

// ==========================================
// 🌓 Gerenciamento de Tema (Modo Claro / Escuro)
// ==========================================
function initTheme() {
    const savedTheme = localStorage.getItem('torqueos-theme');
    const prefersDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
    const isDark = savedTheme === 'dark' || (!savedTheme && prefersDark) || (!savedTheme && !prefersDark); // padrão dark

    if (savedTheme === 'light') {
        document.documentElement.classList.remove('dark');
        updateThemeToggleUI(false);
    } else {
        document.documentElement.classList.add('dark');
        updateThemeToggleUI(true);
    }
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
    const darkIcon = document.getElementById('theme-toggle-dark-icon');
    const lightIcon = document.getElementById('theme-toggle-light-icon');
    const btn = document.getElementById('theme-toggle-btn');

    if (btn) {
        if (isDark) {
            darkIcon?.classList.add('hidden');
            lightIcon?.classList.remove('hidden');
            btn.setAttribute('title', 'Mudar para Modo Claro');
            btn.setAttribute('aria-label', 'Mudar para Modo Claro');
        } else {
            darkIcon?.classList.remove('hidden');
            lightIcon?.classList.add('hidden');
            btn.setAttribute('title', 'Mudar para Modo Escuro');
            btn.setAttribute('aria-label', 'Mudar para Modo Escuro');
        }
    }
}

// Inicializar scripts na carga da página
function initApp() {
    initTheme();
    initCustomDropdowns();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initApp);
} else {
    initApp();
}