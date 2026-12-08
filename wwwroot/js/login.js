const { act } = require("react");

const botoes = document.querySelectorAll('.categorias-login button');

function trocarIcone(botao, verde) {
    const img = botao.querySelector('img');
    if (!img) return;

    img.src = verde
        ? img.src.replace(/(-verde)?\.svg$/, '-verde.svg')
        : img.src.replace(/-verde\.svg$/, '.svg');
}

botoes.forEach(botao => {
    botao.addEventListener('click', () => {
        // Se o botão já estiver ativo, não faz nada
        if (botao.classList.contains('active')) return;

        // 1. Antes de ativar o novo, reseta o botão que estava ativo
        const botaoAtivoAnterior = document.querySelector('.categorias-login button.active');
        if (botaoAtivoAnterior) {
            botaoAtivoAnterior.classList.remove('active');
            trocarIcone(botaoAtivoAnterior, false);
        }

        // 2. Ativa o botão clicado
        botao.classList.add('active');
        trocarIcone(botao, true);

    /* if (botao === 'active' && botao.dataset.user === 'ouvinte') {
            //TODO: Só aceita o login de uma conta de ouvinte, recusando o login de contas de artista e administrador
        }

        if (botao === 'active' && botao.dataset.user === 'artista') {
            //TODO: Só aceita o login de uma conta de artista, recusando o login de contas de ouvinte e administrador
        }

        if (botao === 'active' && botao.dataset.user === 'administrador') {
            //TODO: Só aceita o login de uma conta de administrador, recusando o login de contas de ouvinte e artista
        }  */
    });
});

// Alterna o ícone entre a versão preta (Fone.svg) e a verde (Fone-verde.svg)
