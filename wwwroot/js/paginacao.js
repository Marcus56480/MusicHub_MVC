
// document.addEventListener("DOMContentLoaded", function () {

//     // Elementos da página
//     const listaUsuarios = document.getElementById("lista-usuarios");
//     const contador = document.getElementById("contador-usuarios");

//     const btnAnterior = document.getElementById("pagina-anterior");
//     const btnProxima = document.getElementById("proxima-pagina");

//     const numerosPaginas = document.getElementById("numeros-paginas");
//     const navegacao = document.getElementById("paginacao");

//     // Configurações
//     const usuarios = Array.from(
//         listaUsuarios.querySelectorAll(".linha-usuario")
//     );

//     const usuariosPorPagina = 5;

//     let paginaAtual = 1;

//     const totalUsuarios = usuarios.length;

//     const totalPaginas = Math.ceil(
//         totalUsuarios / usuariosPorPagina
//     );

//     // Exibe os usuários da página selecionada
//     function mostrarPagina(pagina) {

//         paginaAtual = pagina;

//         const inicio = (paginaAtual - 1) * usuariosPorPagina;
//         const fim = inicio + usuariosPorPagina;

//         usuarios.forEach((usuario, index) => {

//             if (index >= inicio && index < fim) {
//                 usuario.style.display = "";
//             } else {
//                 usuario.style.display = "none";
//             }

//         });

//         atualizarContador();
//         atualizarBotoes();
//         atualizarNumeros();
//     }

//     // Atualiza o contador de usuários
//     function atualizarContador() {

//         const inicio = totalUsuarios === 0
//             ? 0
//             : (paginaAtual - 1) * usuariosPorPagina + 1;

//         const fim = Math.min(
//             paginaAtual * usuariosPorPagina,
//             totalUsuarios
//         );

//         contador.textContent =
//             `Mostrando ${inicio}-${fim} de ${totalUsuarios} Usuários`;
//     }

//     // Atualiza as setas
//     function atualizarBotoes() {

//         btnAnterior.disabled = paginaAtual === 1;

//         btnProxima.disabled = paginaAtual === totalPaginas;
//     }

//     // Cria os números das páginas
//     function atualizarNumeros() {

//         numerosPaginas.innerHTML = "";

//         for (let i = 1; i <= totalPaginas; i++) {

//             const botao = document.createElement("button");

//             botao.type = "button";
//             botao.textContent = i;
//             botao.classList.add("pag-numero");

//             if (i === paginaAtual) {
//                 botao.classList.add("ativo");
//                 botao.setAttribute("aria-current", "page");
//             }

//             botao.addEventListener("click", function () {
//                 mostrarPagina(i);
//             });

//             numerosPaginas.appendChild(botao);
//         }
//     }

//     // Eventos dos botões
//     btnAnterior.addEventListener("click", function () {

//         if (paginaAtual > 1) {
//             mostrarPagina(paginaAtual - 1);
//         }

//     });

//     btnProxima.addEventListener("click", function () {

//         if (paginaAtual < totalPaginas) {
//             mostrarPagina(paginaAtual + 1);
//         }

//     });

//     // Oculta a paginação se não houver necessidade
//     navegacao.hidden = totalPaginas <= 1;

//     // Inicialização
//     mostrarPagina(1);

// });

const usuarios = document.querySelectorAll(".tabela");

const btnAnterior = document.getElementById("pagina-anterior");

const btnProxima = document.getElementById("proxima-pagina");

const numeroPaginas = document.getElementById("numeros-paginas");

const informacoespaginacao = Document.getElementById("InformacaoPagina");

const usuariosPorPagina = 5;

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