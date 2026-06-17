function NotificacionExito(mensaje) {
    $.jGrowl(mensaje, {
        life: 2000,
        theme: 'manilla',
        close: function (e, m, o) {
            location.reload();
        }
    });
}

function Generaracion(mensaje) {
    $.jGrowl(mensaje, {
        theme: 'exito',
        close: function (e, m, o) {
          
        }
    });
}

function Generacion2(mensaje) {
    $.jGrowl(mensaje, {
        theme: 'exito2',
        close: function (e, m, o) {

        }
    });
}

function ErrorValidacion(mensaje) {
    $.jGrowl(mensaje, {
        life: 6000,
        theme: 'error'
    });
}

function NotificacionExitosinreload(mensaje) {
    $.jGrowl(mensaje, {
        life: 2000,
        theme: 'manilla',
    });
}


function NotificacionExitosinreloaduri(mensaje, uri, time) {
    $.jGrowl(mensaje, {
        life: time,
        theme: 'manilla',
        close: function (e, m, o) {
            window.location.href = uri;
        }
    });
}
