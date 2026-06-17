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

$("body").on("keypress", ".letras", function (key) {
    if ((key.charCode < 97 || key.charCode > 122)//letras mayusculas
        && (key.charCode < 65 || key.charCode > 90) //letras minusculas
        && (key.charCode != 45) //retroceso
        && (key.charCode != 241) //ñ
         && (key.charCode != 209) //Ñ
         && (key.charCode != 32) //espacio
         && (key.charCode != 225) //á
         && (key.charCode != 233) //é
         && (key.charCode != 237) //í
         && (key.charCode != 243) //ó
         && (key.charCode != 250) //ú
         && (key.charCode != 193) //Á
         && (key.charCode != 201) //É
         && (key.charCode != 205) //Í
         && (key.charCode != 211) //Ó
         && (key.charCode != 218) //Ú
        )
        return false;
});

$(document).on("paste", ".letras", function (e) {
    var charCode = 0;
    var str = e.originalEvent.clipboardData.getData('text');
    for (var i = 0; i < str.length; i++) {
        charCode = str.charCodeAt(i);
        if ((charCode < 97 || charCode > 122)//letras mayusculas
            && (charCode < 65 || charCode > 90) //letras minusculas
            && (charCode != 45) //retroceso
            && (charCode != 241) //ñ
             && (charCode != 209) //Ñ
             && (charCode != 32) //espacio
             && (charCode != 225) //á
             && (charCode != 233) //é
             && (charCode != 237) //í
             && (charCode != 243) //ó
             && (charCode != 250) //ú
             && (charCode != 193) //Á
             && (charCode != 201) //É
             && (charCode != 205) //Í
             && (charCode != 211) //Ó
             && (charCode != 218)) //Ú
        {
            e.preventDefault();
        }
    }
});

$(document).on("paste", ".coordenadas", function (evt) {
    var code = evt.keyCode;

    var charCode = 0;
    var str = evt.originalEvent.clipboardData.getData('text');
    for (var i = 0; i < str.length; i++) {
        charCode = str.charCodeAt(i);

        if ((charCode >= 48 && charCode <= 57) || (charCode == 46 || $(this).val().indexOf(".") == -1) || charCode == 45) {
        } else {
            evt.preventDefault();
        }
    }

});

$(document).on("keypress", ".coordenadas", function (evt) {
    var charCode = evt.keyCode;

    if ((charCode >= 48 && charCode <= 57) || (charCode == 46 || $(this).val().indexOf(".")==-1) || charCode==45) {

    } else {
        evt.preventDefault();
    }

});

$(document).on("paste", ".numeros", function (evt) {
    var code = evt.keyCode;

    var charCode = 0;
    var str = evt.originalEvent.clipboardData.getData('text');
    for (var i = 0; i < str.length; i++) {
        charCode = str.charCodeAt(i);
        if (charCode >= 48 && charCode <= 57) {
        } else {
            evt.preventDefault();
        }
    }

});