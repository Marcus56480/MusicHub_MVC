        // abre/fecha o painel de filtros
        const btn = document.getElementById('btn-filtro');
        const painel = document.getElementById('painel-filtro');
        btn.addEventListener('click', () => {
            painel.hidden = !painel.hidden;
            btn.setAttribute('aria-expanded', String(!painel.hidden));
        });
        document.addEventListener('click', e => {
            if (!e.target.closest('.filtro')) { painel.hidden = true; }
        });
