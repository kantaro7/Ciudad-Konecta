function NotificacionExito(mensaje) {
    $.jGrowl(mensaje, {
        life: 6000,
        theme: 'success',
        //close: function (e, m, o) {
        //    location.reload();
        //}
    });
}
function ErrorValidacion(mensaje) {
    $.jGrowl(mensaje, {
        life: 6000,
        theme: 'error'
    });
}

