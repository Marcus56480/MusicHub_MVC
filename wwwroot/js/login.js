const botoes = document.querySelectorAll('.categorias-login button');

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
    });
});

// Alterna o ícone entre a versão preta (Fone.svg) e a verde (Fone-verde.svg)
function trocarIcone(botao, verde) {
    const img = botao.querySelector('img');
    if (!img) return;

    img.src = verde
        ? img.src.replace(/(-verde)?\.svg$/, '-verde.svg')
        : img.src.replace(/-verde\.svg$/, '.svg');
}