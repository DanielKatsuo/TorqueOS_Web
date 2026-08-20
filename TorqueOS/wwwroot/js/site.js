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

// Inicializar tema na carga da página
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initTheme);
} else {
    initTheme();
}