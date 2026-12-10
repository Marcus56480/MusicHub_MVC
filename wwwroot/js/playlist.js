(function () {
  const btnPlay = document.getElementById("btnPlay");
  const tracks = document.querySelectorAll(".track");

  function setPlaying(isPlaying) {
    const icon = btnPlay.querySelector("i");
    icon.classList.toggle("fa-play", !isPlaying);
    icon.classList.toggle("fa-pause", isPlaying);
    btnPlay.setAttribute("aria-label", isPlaying ? "Pausar" : "Reproduzir");
  }

  // Play / pause geral
  btnPlay.addEventListener("click", function () {
    const isPlaying = btnPlay.querySelector("i").classList.contains("fa-play");
    if (isPlaying && !document.querySelector(".track.is-active") && tracks.length) {
      tracks[0].classList.add("is-active");
    }
    setPlaying(isPlaying);
  });

  tracks.forEach(function (row) {
    // Clicar na linha seleciona e toca a música
    row.addEventListener("click", function () {
      tracks.forEach(function (t) { t.classList.remove("is-active"); });
      row.classList.add("is-active");
      setPlaying(true);
    });

    // Curtir / descurtir (coração cheio <-> contorno)
    const like = row.querySelector(".btn-like");
    like.addEventListener("click", function (e) {
      e.stopPropagation();
      const icon = like.querySelector("i");
      const off = like.classList.toggle("is-off");
      icon.classList.toggle("fa-solid", !off);
      icon.classList.toggle("fa-regular", off);
    });
  });
})();
