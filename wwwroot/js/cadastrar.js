
    (function () {
        const select = document.getElementById('TipoUsuario');
        const blocos = {
            Administrador: [document.getElementById('campo-nif')],
            Artista: [
                document.getElementById('campo-artista'),
                document.getElementById('campo-genero')
            ]
        };

        function atualizar() {
            Object.entries(blocos).forEach(([tipo, lista]) => {
                const ativo = select.value === tipo;
                lista.forEach(bloco => {
                    bloco.hidden = !ativo;
                    bloco.querySelectorAll('input, select').forEach(c => c.disabled = !ativo);
                });
            });
        }

        select.addEventListener('change', atualizar);
        atualizar();
    })();
