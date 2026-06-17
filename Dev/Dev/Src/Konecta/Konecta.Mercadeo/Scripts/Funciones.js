///<reference path="C:\Users\ivan.maiolino\Documents\Visual Studio 2013\Projects\_Konecta\Src\Konecta\Konecta.Mercadeo\Content/js/sweetalert.min.js" />

function msjs(Titulo,Mensaje,Tipo) {
    sweetAlert(Titulo, Mensaje, Tipo);
}

function SoloNumero(e) {
    tecla = (document.all) ? e.keyCode : e.which;

    //Tecla de retroceso para borrar, siempre la permite
    if (tecla == 8) {
        return true;
    }
    // Patron de entrada, en este caso solo acepta numeros
    patron = /[0-9]/;
    tecla_final = String.fromCharCode(tecla);
    return patron.test(tecla_final);
}
