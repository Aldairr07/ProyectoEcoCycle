window.ecInitScrollReveal = function () {
    const elementos = document.querySelectorAll('.eh-reveal');
    if (!elementos.length) return;

    const observer = new IntersectionObserver((entradas) => {
        entradas.forEach(entrada => {
            if (entrada.isIntersecting) {
                entrada.target.classList.add('eh-visible');
                observer.unobserve(entrada.target);
            }
        });
    }, { threshold: 0.15 });

    elementos.forEach(el => observer.observe(el));
};

window.ecInitCounters = function () {
    const contadores = document.querySelectorAll('.eh-counter[data-target]');
    if (!contadores.length) return;

    const animar = (el) => {
        const destino = parseFloat(el.getAttribute('data-target')) || 0;
        const decimales = el.getAttribute('data-decimals') === '1' ? 1 : 0;
        const duracion = 1400;
        const inicio = performance.now();

        const paso = (ahora) => {
            const progreso = Math.min((ahora - inicio) / duracion, 1);
            const facilitado = 1 - Math.pow(1 - progreso, 3);
            const valor = destino * facilitado;
            el.textContent = decimales === 1 ? valor.toFixed(1) : Math.round(valor).toLocaleString('es-MX');

            if (progreso < 1) {
                requestAnimationFrame(paso);
            } else {
                el.textContent = decimales === 1 ? destino.toFixed(1) : Math.round(destino).toLocaleString('es-MX');
            }
        };

        requestAnimationFrame(paso);
    };

    const observer = new IntersectionObserver((entradas) => {
        entradas.forEach(entrada => {
            if (entrada.isIntersecting) {
                animar(entrada.target);
                observer.unobserve(entrada.target);
            }
        });
    }, { threshold: 0.4 });

    contadores.forEach(el => observer.observe(el));
};
