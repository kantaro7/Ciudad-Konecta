
var value = $(window).height();
value = value - 100;
value = value + "px";
$("#main").css("min-height", value);
$("body").width($(window).width());

var slide = 2;
if ($(window).width() > 400) {
    slide = 3;
    var width = $(window).width() + "px";
    var height = ($(window).height() / 4) + "px";

    var inner = (width / 4) + "px";
    $(".swp-container").css("width", width);
    $(".swp-container").css("height", height);
    $(".swp-slide").css("width", inner);
}
if ($(window).width() < 400) {
    slide = 3;
    var width = $(window).width() + "px";
    var height = ($(window).height() / 5) + "px";
    var inner = (width / 5) + "px";
}
$(".swp-container").css("width", width);
$(".swp-container").css("height", height);
$(".swp-slide").css("width", inner);
$(".swp-container").css("min-height", "180px");
var mySwiper = new Swiper('#sw1', {
    slidesPerView: slide,
    freeMode: true,
    freeModeFluid: true,
});
var mySwiper = new Swiper('#sw2', {
    slidesPerView: 3,
    freeMode: true,
    freeModeFluid: true,
    //Enable Scrollbar

});

var mySwiper = new Swiper('#sw3', {
    slidesPerView: 3,
    freeMode: true,
    freeModeFluid: true,

});
var mySwiper = new Swiper('#sw4', {
    slidesPerView: 3,
    freeMode: true,
    freeModeFluid: true,

});