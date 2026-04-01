function opisZemlje(naziv) {
    const width = 400;
    const height = 300;
    const left = (screen.width - width) / 2;
    const top = (screen.height - height) / 2;

    const url = '/Home/DetaljiZemlje?naziv=' + encodeURIComponent(naziv);

    window.open(
        url,
        '_blank',
        `width=${width},height=${height},top=${top},left=${left},resizable=no`
    );
}

let trenutnaHimna = null;
function pustiHimnu(putanja) {
    ugasiHimnu();
    trenutnaHimna = new Audio(putanja).play();
}

function ugasiHimnu() {
    if (trenutnaHimna) {
        trenutnaHimna.pause();
        trenutnaHimna = null;
    }
}