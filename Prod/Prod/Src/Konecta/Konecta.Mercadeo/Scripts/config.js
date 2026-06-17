$(".marca").click(function () {
    $('#collapseFour').collapse("toggle");
    $('#collapseOne').collapse("toggle");
    $('#collapseTwo').collapse("hide");
    $('#collapseFive').collapse("hide");
    $('#collapseThree').collapse("hide");
    $('#collapseSix').collapse("hide");
});

$(".categoria").click(function () {
    $('#collapseTwo').collapse("toggle");
    $('#collapseFive').collapse("toggle");
    $('#collapseThree').collapse("hide");
    $('#collapseSix').collapse("hide");
    $('#collapseFour').collapse("hide");
    $('#collapseOne').collapse("hide");
});

$(".producto").click(function () {
    $('#collapseThree').collapse("toggle");
    $('#collapseSix').collapse("toggle");
    $('#collapseFour').collapse("hide");
    $('#collapseOne').collapse("hide");
    $('#collapseTwo').collapse("hide");
    $('#collapseFive').collapse("hide");
});