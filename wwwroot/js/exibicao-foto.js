const InputFoto = document.querySelector(".foto");
const CampoFoto = document.getElementById("campo-foto");

let UrlImage;

InputFoto.addEventListener("change", function () {
    const arquivo = InputFoto.files[0];

    if (arquivo) {
        if (UrlImage) {
            URL.revokeObjectURL(UrlImage);
        }

        UrlImage = URL.createObjectURL(arquivo);

        CampoFoto.innerHTML = "";

        CampoFoto.style.backgroundImage = `url("${UrlImage}")`;

    }
});
