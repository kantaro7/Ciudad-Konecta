
var value = $(window).height();
value = value - 100;
value = value + "px";
$("#main").css("min-height", value);
$("body").width($(window).width());

var slide = 3;
$(".swp-container").css("height", "150px");
$(".swp-slide").css("width", "120px");
var width = $(window).width() + "px";
if ($(window).width() > 380) {
    $(".swp-container").css("height", "140px");
    slide = 4;  
}
if ($(window).width() > 520) {
    $(".swp-container").css("height", "150px");
    slide = 5;
}
if ($(window).width() > 620) {
    $(".swp-container").css("height", "160px");
    slide = 7;
}

$(".swp-container").css("width", width);


var mySwiperPromo = new Swiper('#sw1', {
    slidesPerView: slide,
    freeMode: true,
    freeModeFluid: true
})
var mySwiperCupones = new Swiper('#sw2', {
    slidesPerView: slide,
    freeMode: true,
    freeModeFluid: true
    //Enable Scrollbar
});

var mySwiperEventos = new Swiper('#sw3', {
    slidesPerView: slide,
    freeMode: true,
    freeModeFluid: true

});
var mySwiperArticulos = new Swiper('#sw4', {
    slidesPerView: slide,
    freeMode: true,
    freeModeFluid: true

});