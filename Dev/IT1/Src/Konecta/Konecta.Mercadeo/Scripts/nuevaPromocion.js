function handleFiles(files) {
    var excelFile,
        fileReader = new FileReader();

    $("#result").hide();
    $("#loader2").show();

    fileReader.onload = function (e) {
        var buffer = new Uint8Array(fileReader.result);

        $.ig.excel.Workbook.load(buffer, function (workbook) {
            var column, row, newRow, cellValue, columnIndex, i,
                worksheet = workbook.worksheets(0),
                columnsNumber = 0,
                gridColumns = [],
                data = [],
                worksheetRowsCount;


            // Both the columns and rows in the worksheet are lazily created and because of this most of the time worksheet.columns().count() will return 0
            // So to get the number of columns we read the values in the first row and count. When value is null we stop counting columns:
            while (worksheet.rows(0).getCellValue(columnsNumber)) {
                columnsNumber++;
            }

            // Iterating through cells in first row and use the cell text as key and header text for the grid columns
            for (columnIndex = 0; columnIndex < columnsNumber; columnIndex++) {
                column = worksheet.rows(0).getCellText(columnIndex);
                gridColumns.push({ headerText: column, key: column });
                //Agregar los nombres de la columna a la lista
                var x = document.getElementById("listColumnas");
                var option = document.createElement("option");
                option.text = (column);
                x.add(option);
            }

            // We start iterating from 1, because we already read the first row to build the gridColumns array above
            // We use each cell value and add it to json array, which will be used as dataSource for the grid
            for (i = 1, worksheetRowsCount = worksheet.rows().count() ; i < worksheetRowsCount; i++) {
                newRow = {};
                row = worksheet.rows(i);

                for (columnIndex = 0; columnIndex < columnsNumber; columnIndex++) {
                    cellValue = row.getCellText(columnIndex);
                    newRow[gridColumns[columnIndex].key] = cellValue;
                }

                data.push(newRow);
            }
            $("#loader2").hide();
            // we can also skip passing the gridColumns use autoGenerateColumns = true, or modify the gridColumns array
            createGrid(data, gridColumns);
        }, function (error) {
            $("#result").text("The format of the file you have selected is not supported. Please select a valid Excel file ('.xls, *.xlsx').");
            $("#result").show(1000);
        });
    }

    if (files.length > 0) {
        excelFile = files[0];
        if (excelFile.type === "application/vnd.ms-excel" || excelFile.type === "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") {
            fileReader.readAsArrayBuffer(excelFile);
        } else {
            $("#result").text("The format of the file you have selected is not supported. Please select a valid Excel file ('.xls, *.xlsx').");
            $("#result").show(1000);
        }
    }

}

function createGrid(data, gridColumns) {
    if ($("#grid1").data("igGrid") !== undefined) {
        $("#grid1").igGrid("destroy");
    }
    $("#grid1").igGrid({
        columns: gridColumns,
        autoGenerateColumns: true,
        dataSource: data,
        width: "100%"
    });
}



window.ArregloExcel = [];
window.ArregloCedulas = [];
window.ArregloMedios = [];
window.stringArray = new Array();
window.data = new FormData();



$("#datepicker").datepicker({
    altField: "#fechainicio",
    dateFormat: "yy-mm-dd",
    defaultDate: "+1w",
    changeMonth: true,
    numberOfMonths: 1,
    monthNamesShort: [ "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" ],
    onClose: function (selectedDate) {
        $("#datepicker2").datepicker("option", "minDate", selectedDate);
    }
});

$("#datepicker2").datepicker({
    altField: "#fechafin",
    dateFormat: "yy-mm-dd",
    defaultDate: "+1w",
    changeMonth: true,
    numberOfMonths: 1,
    monthNamesShort: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
    onClose: function (selectedDate) {
        $("#fechaEvento").datepicker("option", "minDate", selectedDate);
        $("#visorfecha").text(selectedDate);
    }
});

$("#fechaEvento").datepicker({
    altField: "#fechafin",
    dateFormat: "yy-mm-dd",
    //timeFormat:  "hh:mm:ss",
    defaultDate: "+1w",
    changeMonth: true,
    numberOfMonths: 1,
    monthNamesShort: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
    onClose: function (selectedDate) {
        //$("#datepicker").datepicker("option", "maxDate", selectedDate);
    }
           
});
        
       
        
$(document).ready(function () {

    $("#loader").hide();
    $("#GrupoVenta").hide();
    $("#tabla-entradas").hide();

    $("#DisponibleVenta").click(function () {
        if (document.getElementById('DisponibleVenta').checked) {
            $("#GrupoVenta").show('slow');
            $("#tabla-entradas").show('slow');
        } else {
            $("#GrupoVenta").hide('slow');
            $("#tabla-entradas").hide('slow');
        }

    });
    var tipobeneficio;
    var empresa;
    var categoria;
    var CodMedio;
    var CodMediosAgregados;

    console.log(categoria);

    var TipoExcel;

    $('#listempresa').on('change', function () {
        empresa = $(this).val();
    });
    $('#categoria').on('change', function () {
        categoria = $(this).val();
        console.log(categoria);
    });

    $('#listMedios').on('change', function () {
        CodMedio = $(this).val();
    })

    $('#listMediosAgregados').on('change', function () {
        CodMediosAgregados = parseInt($(this).val());
        ImagenVisor(CodMediosAgregados);
    })

    $('#datepicker').datepicker();
    $('#datepicker').datepicker('setDate', 'today');
    $("#datepicker").datepicker("option", "minDate", 'today');
    $('#datepicker2').datepicker();
    $('#datepicker2').datepicker('setDate', 'today');


});

$("#nombreBeneficio").keyup(function () {
    $("#visornombre").text($("#nombreBeneficio").val().toUpperCase());
});
function selectInCombo(combo, val) {
    for (var indice = 0 ; indice < document.getElementById(combo).length; indice++) {
        if (document.getElementById(combo).options[indice].value == val)
            document.getElementById(combo).selectedIndex = indice;
    }
}
$("#tipobeneficio").on('change', function () {

    var tipo = document.getElementById("tipobeneficio");
    var codigo = tipo.options[tipo.selectedIndex].value;


    if (codigo == 5 || codigo == 3)
    {

        document.getElementById("botonExcelArriba").disabled = true;
        document.getElementById("btnCargarCedula").disabled = false;
        $("#GrupoVenta").show();
        $("#tabla-entradas").show();
        $("#DisponibleVenta").prop("checked", true);
        $("#LabelDispVenta").prop("checked", true);
        //document.getElementById("DisponibleVenta").disabled = true;
        //document.getElementById("LabelDispVenta").disabled = true;
        $("#SelectTipoEntrada").show('slow');
        $("#LabelDispVenta").show('slow');
        $("#FechaHoraEvento").show('slow');
        document.getElementById("DivBotonCargarExelEntrada").style.display = 'block';
        document.getElementById("BtnCargarExcelNoEVENTO").style.display = 'none';
        document.getElementById("DivBotonCargarExelEntrada").disabled = false;
        document.getElementById("BtnCargarExcelCedula").style.display = 'none';
    }
    else if (codigo == 9)
    {
        document.getElementById("botonExcelArriba").disabled = true;
        document.getElementById("btnCargarCedula").disabled = false;
        $("#GrupoVenta").show();
        $("#tabla-entradas").show();
        $("#DisponibleVenta").prop("checked", true);
        $("#LabelDispVenta").prop("checked", true);
        //document.getElementById("DisponibleVenta").disabled = true;
        //document.getElementById("LabelDispVenta").disabled = true;
        $("#LabelDispVenta").hide('slow');
        $("#SelectTipoEntrada").hide('slow');
        selectInCombo("TipoEntrada", 0);
        $("#FechaHoraEvento").hide('slow');
        document.getElementById("DivBotonCargarExelEntrada").style.display = 'block';
        document.getElementById("BtnCargarExcelNoEVENTO").style.display = 'none';
        document.getElementById("DivBotonCargarExelEntrada").disabled = false;
        document.getElementById("BtnCargarExcelCedula").style.display = 'none';
    }
    else if (codigo == 1 || codigo == 4 || codigo == 7)
    {
        document.getElementById("botonExcelArriba").disabled = false;
        document.getElementById("btnCargarCedula").disabled = false;
        $("#GrupoVenta").hide();
        $("#tabla-entradas").hide();
        $("#LabelDispVenta").hide('slow');
        $("#FechaHoraEvento").hide('slow');
        $("#DisponibleVenta").prop("checked", false);
        $("#LabelDispVenta").prop("checked", false);
        document.getElementById("DivBotonCargarExelEntrada").style.display = 'none';
        document.getElementById("BtnCargarExcelNoEVENTO").style.display = 'block';
        document.getElementById("BtnCargarExcelCedula").style.display = 'none';
    }
    else if (codigo == 2)
    {
        document.getElementById("botonExcelArriba").disabled = true;
        document.getElementById("btnCargarCedula").disabled = false;
        $("#GrupoVenta").hide();
        $("#tabla-entradas").hide();
        $("#LabelDispVenta").hide('slow');
        $("#FechaHoraEvento").hide('slow');
        $("#DisponibleVenta").prop("checked", false);
        $("#LabelDispVenta").prop("checked", false);
        document.getElementById("DivBotonCargarExelEntrada").style.display = 'none';
        document.getElementById("BtnCargarExcelNoEVENTO").style.display = 'none';
        document.getElementById("BtnCargarExcelCedula").style.display = 'block';
        document.getElementById("BtnCargarExcelCedula").hidden = 'false';

    }
    else
    {
        document.getElementById("botonExcelArriba").disabled = true;
        document.getElementById("btnCargarCedula").disabled = true;
        $("#GrupoVenta").hide();
        $("#tabla-entradas").hide();
        $("#LabelDispVenta").hide('slow');
        $("#FechaHoraEvento").hide('slow');
        $("#DisponibleVenta").prop("checked", false);
        $("#LabelDispVenta").prop("checked", false);
        document.getElementById("DivBotonCargarExelEntrada").style.display = 'none';
        document.getElementById("BtnCargarExcelNoEVENTO").style.display = 'block';
        document.getElementById("BtnCargarExcelCedula").style.display = 'none';
    }

});

function AbrirExcel(Codigo) {
    TipoExcel = Codigo;
    if (TipoExcel == 1) {
        if (ArregloExcel.length > 0) {
            $('#cantidadBeneficios').val("");
            document.getElementById("cantidadBeneficios").disabled = false;
            $("#botonExcelArriba").text("Cargar Excel");
            ArregloExcel = [];
            resetModal();
            return;
        }
    } else if (TipoExcel == 2) {
        if (ArregloCedulas.length > 0) {
            $("#loader").show();
            $.ajax({
                url: "CancelarCedulas",
                data: null,
                type: "POST",
                contentType: false,
                processData: false,
                success: function (res) {
                    $("#cantidadBeneficios").val("");
                    document.getElementById("cantidadBeneficios").disabled = false;
                    $("#btnCargarCedula").text("Cargar Cedulas");
                    ArregloCedulas = [];
                    resetModal();
                    $("#loader").hide();
                    return;
                },
                error: function () {
                    $("#loader").hide();
                    msjs("Error", "Ocurrio un error retirando las cedulas, se recomienda recargar la pagina", "error");
                    return;
                }
            })
            return;
        }
    }
            
    var modal = document.getElementById('dialog');
    modal.style.display = "block";
    $("#loader2").hide();
            
}


btnCancelarExcel.onclick = function () {

    var modal = document.getElementById('dialog');
    $('#dialog').removeData();
    modal.style.display = "none";

    $('#cantidadBeneficios').val("");
    document.getElementById("cantidadBeneficios").disabled = false;
    $("#botonExcelArriba").text("Cargar Excel");
    ArregloExcel = [];
    resetModal();

}

btnGuardarExcel.onclick = function () {
    var ArrayCodigosExcel = [];
    var table = document.getElementById("grid1");
    var index = document.getElementById("listColumnas").value;

    if (index == "") {
        msjs("Advertencia", "No se encontraron codigos.", "warning");
    } else {
        for (var r = 1, n = table.rows.length; r < n; r++) {
            var valortabla = table.rows[r].cells[0].innerHTML;
            ArrayCodigosExcel.push(valortabla.toString());
        }

        if (TipoExcel == 1) {//Por Cantidad
            ArregloExcel = ArrayCodigosExcel;
            $('#cantidadBeneficios').val(ArregloExcel.length);
            document.getElementById("cantidadBeneficios").disabled = true;

            $("#botonExcelArriba").text("Quitar Excel");
        }else if (TipoExcel == 0) {//Por Tipo Entrada

            ArrayCodigoTipoEntrada = ArrayCodigosExcel;
            ArrayTipoEntradaEnvio.push({ "CodigoTipo": CodigoTipo, "ValorCodigo": ArrayCodigoTipoEntrada });

            $('#Cantidad').val(ArrayCodigoTipoEntrada.length);
            document.getElementById("Cantidad").disabled = true;

        } else if (TipoExcel == 2) {
            ArregloCedulas = ArrayCodigosExcel;
            GuardarCedulas();
        }

        var modal = document.getElementById('dialog');
        modal.style.display = "none";
    }
            


}

$("#btnCargarImg").click(function () {
    $("#cargaimg").trigger('click');
});

function readURL(input) {

    var fileName = document.getElementById("cargaimg").value

    if (input.files && input.files[0]) {

        var inputPathImg = document.getElementById('PathImg');
        //inputPathImg.value = fileName.split(/(\\|\/)/g).pop()


        var reader = new FileReader();

        reader.onload = function (e) {

            $('#visorimagen')
                .attr('src', e.target.result)
        };

        reader.readAsDataURL(input.files[0]);
    }

}

function resetModal() {

    var file = document.getElementById("inputExcel");
    file.removeAttribute('value');
    file.parentNode.replaceChild(file.cloneNode(true), file);

    $("#grid1").html("");
    $("#listColumnas").html("");
    //$("#listColumnas option").remove();

}

var ArrayCodigoMedio = [];
var ArrayCodigoTipoEntrada = [];
var ArrayTipoEntradaEnvio = [];
function AgregarMedio() {

    var MedioRepetido = false;
    var Medio = $('#listMedios option:selected').val();


    if (Medio != -1) {


        for (var i = 0; i < ArrayCodigoMedio.length; i++) {
            if (ArrayCodigoMedio[i] == Medio) {
                MedioRepetido = true;
            }
        }

        if (MedioRepetido == false) {


            var x = document.getElementById("listMediosAgregados");
            var option = document.createElement("option");
            var mensaje = $("#MensajeBeneficio").val();
            var imagen = document.getElementById("listMediosAgregados");
            var valormedio = $('#listMedios option:selected').text();
            var imagen = document.getElementById("visorimagen").getAttribute('src');


            if (mensaje != "" && valormedio != "" && imagen != "") {

                var length = $('#listMediosAgregados > option').length;
                $('#listMediosAgregados').attr('size', length + 1)

                option.value = ($('#listMedios option:selected').val());
                option.text = ($('#listMedios option:selected').text());
                x.add(option);

                var datosMedio = {};
                datosMedio["Codigo"] = $('#listMedios option:selected').val();
                datosMedio["Descripcion"] = $('#listMedios option:selected').text();

                $.ajax({
                    url: "AgregarMedio",
                    type: "POST",
                    data: function () {
                        var data = new FormData();
                        data.append("ImagenMedio", $('#cargaimg').get(0).files[0]);
                        data.append("CodigoMedio", $('#listMedios option:selected').val());
                        data.append("DescripcionMedio", $('#listMedios option:selected').text());
                        data.append("MensajeMedio", $("#MensajeBeneficio").val());
                        return data;
                    }(),
                    contentType: false,
                    processData: false,
                    success: function (response) {
                        if (parseInt(response) == 1) {
                            msjs("Advertencia", "Debe ingresar una imagen.", "warning");

                        } else if (parseInt(response) == 2) {
                            msjs("Advertencia", "El medio ya existe.", "warning");

                        } else if (parseInt(response) == 0) {
                            $('#visorimagen')
                                .attr('src', "");//Direccion Imagen SELECCIONE UN MEDIO ../images/SeleccioneMedio
                            $('#MensajeBeneficio').val('');
                            var file = document.getElementById("cargaimg");
                            file.removeAttribute('value');
                            file.parentNode.replaceChild(file.cloneNode(true), file);
                            AgregarFila(2, option);
                            ArrayCodigoMedio.push(parseInt(Medio));
                            $("#listMedios option:selected").remove();
                        }
                    },
                    error: function (jqXHR, textStatus, errorMessage) {
                        console.log(errorMessage);
                        msjs("Error", "Ocurrió el siguiente error: " + errorMessage, "error");
                    }
                });
            } else {

                msjs("Advertencia", "Ingrese todos los campos solicitados para agregar el medio. (Medio de Difusión, Mensaje, Imagen)", "warning");
            }

        } else {
            msjs("Advertencia", "El medio ya esta agregado.", "warning");
        }
    } else {
        msjs("Advertencia", "Debe seleccionar un medio de difusión.", "warning");
    }
}
function QuitarMedio() {

    var x = document.getElementById("listMedios");
    var option = document.createElement("option");

    if ($('#listMediosAgregados option:selected').text() != "") {

        $.ajax({
            url: "EliminarMedioNuevaPromocion",
            type: "POST",
            data: function () {
                var data = new FormData();
                data.append("CodigoMedio", codMedio);
                data.append("codBenef", codBenef)
                return data;
            }(),
            contentType: false,
            processData: false,
            dataType: "json",
            success: function (response) {
                if (response == 0) {
                    option.text = ($('#listMediosAgregados option:selected').text());
                    option.value = ($('#listMediosAgregados option:selected').val());
                    x.add(option);
                    var length = $('#listMediosAgregados > option').length;
                    $('#listMediosAgregados').attr('size', length - 1);

                    $("#listMediosAgregados option:selected").remove();
                }
            },
            error: function (jqXHR, textStatus, errorMessage) {
                msjs("Error", errorMessage, "error");
                console.log(errorMessage);
            }
        });


    } else {
        msjs("Advertencia", "Debe seleccionar un campo", "warning");

    }


}

function ImagenVisor(codigo) {
    $.ajax({
        url: "GetImagenNuevaPromocion",
        data: function () {
            var data = new FormData();
            data.append("CodMedio", codigo);
            return data;
        }(),
        type: "POST",
        contentType: false,
        processData: false,
        success: function (res) {
            //alert(res);
            $("#visorimagen").attr('src', res);
        },
        error: function () {
            msjs("Error", "A ocurrido un error.", "error");
        }

    });
}

function GuardarCedulas() {
    if (ArregloCedulas.length >= 1) {
        $('#loader').show();
        $.ajax({
            url: "CargarCedulas",
            data: function () {
                var data = new FormData();
                data.append("ListCedulas", ArregloCedulas);
                return data;
            }(),
            type: "POST",
            contentType: false,
            processData: false,
            success: function (res) {
                console.log(res);
                $('#loader').hide();
                if (res.length > 0) {
                    if (res.length >= ArregloCedulas.length) {
                        msjs("Error", "Las cedulas no fueron encontradas en el sistema", "error");
                    } else {
                        var msjCedulasNoEncontradas = "Los siguientes usuarios no fueron encontrados en el sistema: ";
                        for (var i = 0; i < res.length; i++) {
                            msjCedulasNoEncontradas += ("\n" + res[i]);
                        }
                        msjCedulasNoEncontradas += ("\n" + "Por favor, corriga los datos y vuelva a intentarlo");
                        msjs("Error", msjCedulasNoEncontradas, "error");
                    }
                } else {
                    msjs("Correcto", "Las cedulas fueron cargadas correctamente", "success");
                    $("#cantidadBeneficios").val(ArregloCedulas.length);
                    document.getElementById("cantidadBeneficios").disabled = true;
                    $("#btnCargarCedula").text("Quitar Cedulas");
                }
                        
            },
            error: function (jqXHR, textStatus, errorMessage) {
                msjs("Error", errorMessage, "error");
            }
        })
    } else {
        msjs("Error", "Debe especificar al menos una cedula", "warning");
    }
}

       

var list = [];



$("#btnGuardar").click(function () {
    var tipoBenef = $("#tipobeneficio").val();
    var CodCategoria = $("#categoria").val();
    var CodEmpresa = $("#listempresa").val();
    var ValidaSelect = true;
    var ValorFechaHoraEvento = ""
    var resValidarGuardar = ValidarGuardar();

    if (ArrayCodigoMedio.length != 0) {
        if (tipoBenef == -1) {
            msjs("Advertencia", "Seleccione un tipo de beneficio.", "warning");
            ValidaSelect = false;
        } else {
            if (CodCategoria == -1) {
                msjs("Advertencia", "Seleccione una categoria para el beneficio.", "warning");
                ValidaSelect = false;
            } else {
                if (CodEmpresa == -1) {
                    msjs("Advertencia", "Debe seleccionar una empresa.", "warning");
                    ValidaSelect = false;
                }// else {
                //    if (array.length == 0 && (tipoBenef == 5 || tipoBenef == 9)) {
                //        msjs("Advertencia", "Se debe agregar la informacion para la venta.", "warning");
                //        ValidaSelect = false;
                //    }
                //}
            }
        }
        //if (!$("#DisponibleVenta").is(':checked') && tipoBenef == 5) {
        //    msjs("Advertencia", "Debes Seleccionar Disponible para la venta", "warning")
        //}
        if (!$("#DisponibleVenta").is(':checked') && tipoBenef == 9) {
            msjs("Advertencia", "Debes Seleccionar Disponible para la venta", "warning")
        }

        if (tipoBenef == 5) {
            ValorFechaHoraEvento = $("#fechaEvento").val() + " " + $("#HoraEvento").val();
            console.log(ValorFechaHoraEvento);
        } else {
            ValorFechaHoraEvento = "";
        }
                

                

        if (ValidaSelect) {
            if (($("#nombreBeneficio").val() != "") && ($("#descripcion").val() != "") && ($("#datepicker").val() != "") && ($("#datepicker2").val() != "")) {

                if (resValidarGuardar == true) {
                    $('#loader').show();
                    var CantArregloExcel = ArregloExcel.lenght;
                    if (ArregloExcel.length == 0) {
                        ArregloExcel = null;
                    }

                    var url9 = '@Url.Action("CrearPromociones","Promociones")';
                    $.ajax({
                        url: url9,
                        type: "POST",
                        data: function () {
                            var data = new FormData();
                            data.append("pNombre", $("#nombreBeneficio").val());
                            data.append("CodExcel", ArregloExcel);
                            data.append("pFechaInicio", $("#datepicker").val());
                            data.append("pFechaFin", $("#datepicker2").val());
                            data.append("pCantidad", $("#cantidadBeneficios").val());
                            data.append("pCodEmpresa", $("#listempresa").val());
                            data.append("pCodTipoBeneficio", $("#tipobeneficio").val());
                            data.append("pCodCategoria", $("#categoria").val())
                            data.append("pValorFechaHoraEvento", ValorFechaHoraEvento);
                            return data;
                        }(),
                        contentType: false,
                        processData: false,
                        dataType: "json",
                        success: function (codigo) {
                            //alert("Guardado con exito.");
                            if (isNaN(codigo) == false) {
                                if ($("#DisponibleVenta").is(':checked')) {
                                    InsertarVentaBeneficio(codigo);
                                }
                                else {
                                    LimpiarGuardar();
                                    msjs("Guardado con exito.", "", "success");
                                    $('#loader').show();
                                    var redirect = '@Url.Action("Index", "Default")';
                                    location.href = redirect;
                                    //$('#loader').hide();
                                }
                            } else {
                                msjs("Error", "Error al crear un beneficio valor devuelto fue: " + codigo, "error");
                            }
                        },
                        error: function (jqXHR, textStatus, errorMessage) {
                            $('#loader').hide();
                            msjs("Error", errorMessage, "error");
                            console.log(errorMessage);
                                    
                        }
                    });


                } else {

                    $('#loader').hide();
                }
            } else {
                $('#loader').hide();
                msjs("Advertencia", "Debe llenar los datos del beneficio.", "warning");
            }
        }
    } else {
        msjs("Advertencia", "Debe agregar un medio", "warning");
    }

});

function InsertarVentaBeneficio(codigo) {
    var obj = { Datos: array };
    var objTipoEntrada = { ListaArrayTipoEntrada: ArrayTipoEntradaEnvio }
    $.ajax({
        url: "InsertarVentaBeneficio",
        type: "POST",
        data:
           JSON.stringify({ celdas: obj, pCodBenef: codigo, CodigosEntradas: objTipoEntrada }),
        contentType: 'application/json',
        dataType: "json",
        success: function (res) {
            //sweetAlert(res,"","success");

            msjs("Guardado con exito.", "", "success");
            //location.reload();
            LimpiarGuardar();
            var redirect = '@Url.Action("Index", "Default")';
            location.href = redirect;
            //$('#loader').hide();
        },
        error: function (jqXHR, textStatus, errorMessage) {
            msjs("Error", "A ocurrido un error.", "error");
            console.log(errorMessage);
            $('#loader').hide();
            location.href = '@Url.Action("NuevaPromocion","Promociones")';
        }
    });
}
        


function LimpiarGuardar() {
    $('#tipobeneficio').val("");
    $('#listempresa').val("");
    $('#nombreBeneficio').val("");
    $('#cantidadBeneficios').val("");
    $('#listMedios').val("");
    $('#MensajeBeneficio').val("");
    $('#listMediosAgregados').text("");
    $('#listMediosAgregados').val("");
    $('#Descripcion').val("");
    $('#Precio').val("");
    $('#Cantidad').val("");
    $('#tablaentradas').empty();
}


var array = [];
var arrayTipo = [];
var EliminarTipo = 0;
var arrayCantidad = [];
var cantidadTipoBenef = 0;
var funcionCantidadTipo = 0;
function AgregarFila(numero, option) {

    if (numero == 1) {//Numero 1 si es tabla de entradas

        if ($('#TipoEntrada').val() == 0 && $("#tipobeneficio").val() != 9) {
            msjs("Advertemcia", "No se puede agregar el tipo de entrada No Asignado a un evento.", "warning");
        }
        else {

            if ($('#TipoEntrada').val() == -1) {
                msjs("Advertencia", "Debe seleccionar un tipo de entrada", "warning");
            } else {
                if (($('#Cantidad').val() != "") && ($('#Precio').val() != "") && ($('#TipoEntrada').val()) != "") {
                    var cant = ValidarCantidad();
                    var bool = VerificarTipoEntrada();

                    if (cant == true && bool == true) {
                        var tabla = document.getElementById("tablaentradas");
                        var tbody = document.createElement("tbody");
                        var tr = document.createElement("TR");

                        var td = document.createElement("TD")
                        var td0 = document.createElement("TD");
                        var td1 = document.createElement("TD");
                        var td2 = document.createElement("TD");
                        var td3 = document.createElement("TD");

                        td.innerHTML = $('#TipoEntrada').val();
                        td.style.display = 'none';
                        td0.innerHTML = $("#TipoEntrada option:selected").text();
                        td1.innerHTML = $('#Precio').val();
                        td2.innerHTML = $('#Cantidad').val();
                        td3.innerHTML = '<button type="button" class="btn btn-default colorbtn"><i class="fa fa-minus"></i></button>';
                        tr.appendChild(td);
                        tr.appendChild(td0);
                        tr.appendChild(td1);
                        tr.appendChild(td2);
                        tr.appendChild(td3);
                        tbody.appendChild(tr);
                        tabla.appendChild(tbody);
                        array.push({
                            "cantidad": parseInt($('#Cantidad').val()),
                            "precio": parseFloat($('#Precio').val()),
                            "tipo": parseFloat($('#TipoEntrada').val())
                        })
                        arrayTipo.push(parseFloat($('#TipoEntrada').val()));
                        arrayCantidad.push(parseInt($('#Cantidad').val()))
                        LimpiarAgregarFila();

                        if ($("#tipobeneficio").val() == 9) {
                            $("#AgregarFilaBoton").hide('slow');
                        }
                        document.getElementById("Cantidad").disabled = false;
                    }

                } else {
                    msjs("Advertencia", "Debe ingresar precio y/o cantidad de entradas.", "warning");
                }
            }
        }
    }
    else {
        //Numero 2, Tabla Medios de Difusion
        var NombreMedio = $("#listMedios option:selected").text();
        var tabla = document.getElementById("TablaMedios");//Selecciona Tabla
        var tbody = document.createElement("tbody");//Creo el Body
        var tr = document.createElement("TR");//Creo Fila
        var td = document.createElement("TD")//Creo Celda
        var td0 = document.createElement("TD");
        var td1 = document.createElement("TD");
        var td2 = document.createElement("TD");
        //Asigno Valores Celdas
        td.innerHTML = option.value;//CodigoMedio
        td.style.display = 'none';
        td0.innerHTML = option.text;//Nombre Medio
        td1.innerHTML = '<button type="button" id="QuitarMedio" class="btn btn-default colorbtn  pull-right"><i class="fa fa-minus"></i></button> <button type="button" id="VerMedio" class="btn btn-default colorbtn pull-right"><i class="fa fa-eye"></i></button>';
        td2.innerHTML = '';
        //Agrego Celdas a la fila
        tr.appendChild(td);
        tr.appendChild(td0);
        tr.appendChild(td1);
        //Agrego Fila a la Tabla
        tbody.appendChild(tr);
        //Agrego Body a la Tabla
        tabla.appendChild(tbody);
    }
}



function LimpiarAgregarFila() {
    $('#Cantidad').val("");
    $('#Precio').val("");

}
//TABLA ENTRADAS
document.getElementById("tablaentradas").onclick = function (e) {
    // obtenemos el elemento sobre el que se ha hecho click
    if (!e) e = window.event;
    if (!e.target) e.target = e.srcElement;
    if (e.target.className == "btn btn-default colorbtn" || e.target.className == "fa fa-minus") {
        // e.target ahora simboliza la celda en la que hemos hecho click
        // subimos de nivel hasta encontrar un tr
        var TR = e.target;
        while (TR.nodeType == 1 && TR.tagName.toUpperCase() != "TR")
            TR = TR.parentNode;
        var celdas = TR.getElementsByTagName("TD");
        // cogemos la primera celda TD del tr (si existe)
        if (celdas.length != 0)
            // devolvemos su contenido
            EliminarTipo = parseInt(celdas[0].textContent.toString());
        for (var i = 0; i < arrayCantidad.length; i++) {
            if (arrayCantidad[i] == parseInt(celdas[3].innerHTML)) {
                arrayCantidad.splice(i, 1);
                for (var j = 0; j < ArrayTipoEntradaEnvio.length; j++) {
                    ArrayTipoEntradaEnvio.splice(j, parseInt(celdas[3].textContent.toString()));
                    break;
                }
                break;
            }

        }
        var obj2 = { Datos: array };
        $.ajax({
            url: "EliminarDeArray",
            type: "POST",
            data:
                JSON.stringify({ plista: obj2, pindice: EliminarTipo }),
            contentType: 'application/json',
            success: function (response) {
                if (parseInt(response) == 0) {

                }
                else {
                    array = response
                    TR.remove();
                    for (var i = 0; i < arrayTipo.length; i++) {
                        if (arrayTipo[i] == EliminarTipo) {
                            arrayTipo.splice(i, 1);
                            break;
                        }
                    }
                    if ($('#AgregarFilaBoton').is(':hidden')) {
                        $('#AgregarFilaBoton').show('slow');
                    }
                }

            },
            error: function (lista) {
                msjs("Error", "A ocurrido un error.", "error");
            }
        });
    }
}


//TABLA MEDIOS DIFUSION ONCLICK
document.getElementById("TablaMedios").onclick = function (e) {
    // obtenemos el elemento sobre el que se ha hecho click
    if (!e) e = window.event;
    if (!e.target) e.target = e.srcElement;
    if (e.target.id == "QuitarMedio" || e.target.className == "fa fa-minus" || e.target.className == "btn btn-default colorbtn  pull-right") {
        // e.target ahora simboliza la celda en la que hemos hecho click
        // subimos de nivel hasta encontrar un tr
        var TR2 = e.target;
        while (TR2.nodeType == 1 && TR2.tagName.toUpperCase() != "TR")
            TR2 = TR2.parentNode;
        var celdas2 = TR2.getElementsByTagName("TD");
        // cogemos la primera celda TD del tr (si existe)
        if (celdas2.length != 0)
            // devolvemos su contenido
            console.log(ArrayCodigoMedio);
        var CodMedio = parseInt(celdas2[0].textContent.toString());
        var NombreMedio = celdas2[1].textContent.toString();
        var select = document.getElementById("listMedios");
        var opcion = document.createElement("option");
        opcion.text = NombreMedio;
        opcion.value = CodMedio;
        for (var i = 0; i < ArrayCodigoMedio.length; i++) {
            if (ArrayCodigoMedio[i] == parseInt(CodMedio)) {
                ArrayCodigoMedio.splice(i, 1)
                break;
            }
        }
        $.ajax({
            url: "EliminarMedioNuevaPromocion",
            type: "POST",
            data:
            { CodMedio: CodMedio },
            dataType: "json",
            success: function (response) {
                if (parseInt(response) == 0) {
                    $("#visorimagen").attr('src', "");
                    $("#MensajeMedio").val("");
                    $("#MedioSeleccionado").val("");
                    var VerificarGregarMedioLista = false;

                    $("#listMedios option").each(function () {
                        if ($(this).text() == opcion.text) {
                            VerificarGregarMedioLista = true;

                        }
                    });
                    if (VerificarGregarMedioLista == false) {
                        select.add(opcion);
                    }
                    if (ArrayCodigoMedio.length == 0) {
                        $("#MensajeMedio").val("");
                        $("#MedioSeleccionado").val("");
                        $("#visorimagen").attr('src', "");
                    }
                    TR2.remove();
                }
                else {
                    msjs("Error", "Error al eliminar medio.", "error");
                }

            },
            error: function (jqXHR, textStatus, errorMessage) {
                msjs("Error", "A ocurrido un error: " + errorMessage, "error");
            }
        });
    } else {
        if (e.target.id == "VerMedio") {
            var TRMedio = e.target;
            while (TRMedio.nodeType == 1 && TRMedio.tagName.toUpperCase() != "TR")
                TRMedio = TRMedio.parentNode;
            var celdasMedio = TRMedio.getElementsByTagName("TD");
            // cogemos la primera celda TD del tr (si existe)
            if (celdasMedio.length != 0)
                // devolvemos su contenido
                //console.log(ArrayCodigoMedio);
                var CodVerMedio = parseInt(celdasMedio[0].textContent.toString());
            var MedioSeleccionado= celdasMedio[1].textContent.toString();
            $.ajax({
                url: "GetImagenNuevaPromocion",
                type: "POST",
                data:
                { CodMedio: CodVerMedio },
                dataType: "json",
                success: function (res) {
                    if (res != "") {
                        $("#visorimagen").attr('src', res.URL);
                        $("#MensajeMedio").val(res.Descripcion);
                        $("#MedioSeleccionado").val(MedioSeleccionado.toUpperCase());
                    }
                    else {
                        msjs("Error", "Error al Obtener Imagen.", "error");
                    }

                },
                error: function (jqXHR, textStatus, errorMessage) {
                    msjs("Error", "A ocurrido un error: " + errorMessage, "error");
                }
            });
        }
    }
}














function VerificarTipoEntrada() {
    var res = true;
    for (var i = 0; i < arrayTipo.length; i++) {
        if (arrayTipo[i] == parseFloat($('#TipoEntrada').val())) {
            msjs("Advertencia", "Ya esta agregado este tipo de entrada", "warning");
            res = false;
            break;
        }
    }
    return res;
}

function ValidarCantidad() {

    var res = true
    funcionCantidadTipo = 0;
    var cantidadTotalfn = parseInt($('#cantidadBeneficios').val());
    if (cantidadTotalfn < parseInt($('#Cantidad').val())) {
        msjs("Advertencia", "La cantidad de los ticket no pueden ser mayor a la cantidad total del beneficio.", "warning")
        res = false;
    }
    else {

        for (var i = 0; i < arrayCantidad.length; i++) {
            funcionCantidadTipo = funcionCantidadTipo + arrayCantidad[i];
        }
        funcionCantidadTipo = funcionCantidadTipo + parseInt($('#Cantidad').val())

        if (funcionCantidadTipo > cantidadTotalfn) {
            msjs("Advertencia", "La cantidad de los ticket no pueden ser mayor a la cantidad total del beneficio.", "warning")
            res = false;
        }
        else {
            res = true;
        }
    }
    return res;
}

function ValidarGuardar() {


    var res = true;
    cantidadTipoBenef = 0;
    if ($("#DisponibleVenta").prop('checked')) {
        for (var i = 0; i < arrayCantidad.length; i++) {

            cantidadTipoBenef = cantidadTipoBenef + parseInt(arrayCantidad[i])
        }

        if (cantidadTipoBenef != parseInt($('#cantidadBeneficios').val())) {
            msjs("Advertencia", "La suma de todos los tipos de entrada tiene que ser igual a la cantidad de beneficios.", "warning")
            res = false;
        }
    }
    else {
        res = true;
    }


    return res;
}