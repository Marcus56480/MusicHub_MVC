const botoes = document.querySelectorAll('.categorias-login button');

const campoTipo = document.getElementById('TipoUsuario');

function trocarIcone(botao, verde) {
    const img = botao.querySelector('img');
    if (!img) return;

    img.src = verde
        ? img.src.replace(/(-verde)?\.svg$/, '-verde.svg')
        : img.src.replace(/-verde\.svg$/, '.svg');
}

botoes.forEach(botao => {
    botao.addEventListener('click', () => {

        if (botao.classList.contains('active')) return;

        const botaoAtivoAnterior = document.querySelector('.categorias-login button.active');
        if (botaoAtivoAnterior) {
            botaoAtivoAnterior.classList.remove('active');
            trocarIcone(botaoAtivoAnterior, false);
        }

        botao.classList.add('active');
        trocarIcone(botao, true);

        campoTipo.value = botao.dataset.user;
    });
});

const campoSenha = document.getElementById('Senha');
const botaoOlho = document.getElementById('botao-olho');

if (campoSenha && botaoOlho) {
    const olhoAberto = botaoOlho.querySelector('.icone-olho-aberto');
    const olhoFechado = botaoOlho.querySelector('.icone-olho-fechado');

    botaoOlho.addEventListener('click', () => {
        const vaiMostrar = campoSenha.type === 'password';

        campoSenha.type = vaiMostrar ? 'text' : 'password';

        olhoAberto.classList.toggle('oculto', vaiMostrar);
        olhoFechado.classList.toggle('oculto', !vaiMostrar);

        const texto = vaiMostrar ? 'Ocultar senha' : 'Mostrar senha';
        botaoOlho.setAttribute('aria-label', texto);
        botaoOlho.title = texto;
    });
}
