document.addEventListener("DOMContentLoaded", function () {
    const botao = document.getElementById("menu");
    const aside = document.querySelector(".menu-lateral");

    if (!botao || !aside) return;

    botao.addEventListener("click", function () {
        const aberto = aside.classList.toggle("aberto");
        botao.setAttribute("aria-expanded", aberto);
    });

    document.addEventListener("click", function (e) {
    if (!aside.contains(e.target) && !botao.contains(e.target)) {
        aside.classList.remove("aberto");
        botao.setAttribute("aria-expanded", "false");
    }
});
});