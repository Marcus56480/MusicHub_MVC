const usuarios = document.querySelectorAll(".linha-usuario");

const busca = document.getElementById("busca");

const btnAnterior = document.getElementById("pagina-anterior");

const btnProxima = document.getElementById("proxima-pagina");

const numeroPaginas = document.getElementById("numeros-paginas");

const informacoespaginacao = document.getElementById("InformacaoPagina");

const usuariosPorPagina = 7;

let paginaAtual = 1;

let usuariosFiltrados = Array.from(usuarios);

let totalPaginas

function AtualizarPaginacao()
{
    totalPaginas = Math.max(1, Math.ceil(
        usuariosFiltrados.length / usuariosPorPagina));

    const inicio = (paginaAtual - 1) * usuariosPorPagina;

    const fim = inicio + usuariosPorPagina;

    usuarios.forEach(function (usuario){
        usuario.style.display = "none";
    });

    usuariosFiltrados.forEach(function (usuario, Indice){
        if (Indice >= inicio && Indice < fim)
        {
            usuario.style.display = "grid";
        }
    });

    const quantidadeExibida = Math.min(
        usuariosPorPagina, usuariosFiltrados.length - inicio
    )

    numeroPaginas.textContent = paginaAtual;

    informacoespaginacao.textContent =
    `Mostrando ${quantidadeExibida} de ${usuariosFiltrados.length} de Usuarios`

    btnAnterior.disabled = paginaAtual === 1;

    btnProxima.disabled = paginaAtual === totalPaginas;
} 

function PesquisarUsuarios()
{
    const textoBusca = busca.ariaValueMax.toLowerCase();

    usuariosFiltrados = Array.from(usuarios).filter(function (usuario){
        const textoUsuario = usuario.dataset.busca.toLowerCase();

        return textoUsuario.includes(textoBusca);
    })

    paginaAtual = 1;

    AtualizarPaginacao();
}

busca.addEventListener("input", PesquisarUsuarios);

btnProxima.addEventListener("click", function (){
    if (paginaAtual < totalPaginas)
    {
        paginaAtual++

        AtualizarPaginacao();
    }
});

btnAnterior.addEventListener("click", function () {
    if (paginaAtual > 1)
    {
        paginaAtual--

        AtualizarPaginacao();
    }
});

AtualizarPaginacao();