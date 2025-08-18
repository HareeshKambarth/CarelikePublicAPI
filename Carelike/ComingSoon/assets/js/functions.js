/* Background Images
-------------------------------------------------------------------*/
var pageTopImage = jQuery('#page-top').data('background-image');
var aboutImage = jQuery('#about').data('background-image');
var subscribeImage = jQuery('#subscribe').data('background-image');
var contactImage = jQuery('#contact').data('background-image');

if (pageTopImage) { jQuery('#page-top').css({ 'background-image': 'url(' + pageTopImage + ')' }); };
if (aboutImage) { jQuery('#about').css({ 'background-image': 'url(' + aboutImage + ')' }); };
if (subscribeImage) { jQuery('#subscribe').css({ 'background-image': 'url(' + subscribeImage + ')' }); };
if (contactImage) { jQuery('#contact').css({ 'background-image': 'url(' + contactImage + ')' }); };

/* Background Images End
-------------------------------------------------------------------*/

/* Document Ready function
-------------------------------------------------------------------*/
jQuery(document).ready(function ($) {
    "use strict";


    /* Window Height Resize
    -------------------------------------------------------------------*/
    var windowheight = jQuery(window).height();
    if (windowheight > 650) {
        $('.pattern').removeClass('height-resize');
    }
    /* Window Height Resize End
    -------------------------------------------------------------------*/

    /* Main Menu   
	-------------------------------------------------------------------*/
    $('#main-menu #headernavigation').onePageNav({
        currentClass: 'active',
        changeHash: false,
        scrollSpeed: 750,
        scrollThreshold: 0.5,
        scrollOffset: 0,
        filter: '',
        easing: 'swing'
    });

    /* Main Menu End  
	-------------------------------------------------------------------*/

    /* Time Countdown 
	-------------------------------------------------------------------*/

    var xmas = new Date("May 26, 2016 11:30:00");
    var now = new Date();
    var timeDiff = xmas.getTime() - now.getTime();
    var seconds = Math.floor(timeDiff / 1000);
    console.log(seconds);
    var minutes = Math.floor(seconds / 60);
    var hours = Math.floor(minutes / 60);
    var days = Math.floor(hours / 24);
    hours %= 24;
    minutes %= 60;
    seconds %= 60;

    $('#time_countdown').countDown({

        targetOffset: {
            'day': days,
            'month': 0,
            'year': 0,
            'hour': hours,
            'min': minutes,
            'sec': seconds
        },
        omitWeeks: true
    });

    /* Next Section   
	-------------------------------------------------------------------*/
    $('.next-section .go-to-about').click(function () {
        $('html,body').animate({ scrollTop: $('#about').offset().top }, 1000);
    });
    $('.next-section .go-to-subscribe').click(function () {
        $('html,body').animate({ scrollTop: $('#subscribe').offset().top }, 1000);
    });
    $('.next-section .go-to-contact').click(function () {
        $('html,body').animate({ scrollTop: $('#contact').offset().top }, 1000);
    });
    $('.next-section .go-to-page-top').click(function () {
        $('html,body').animate({ scrollTop: $('#page-top').offset().top }, 1000);
    });

    /* Next Section End
	-------------------------------------------------------------------*/




    /* Subscribe
    -------------------------------------------------------------------*/
    $(".news-letter").ajaxChimp({
        callback: mailchimpResponse,
        url: "http://jeweltheme.us10.list-manage.com/subscribe/post?u=a3e1b6603a9caac983abe3892&amp;id=257cf1a459" // Replace your mailchimp post url inside double quote "".  
    });

    function mailchimpResponse(resp) {
        if (resp.result === 'success') {

            $('.alert-success').html(resp.msg).fadeIn().delay(3000).fadeOut();

        } else if (resp.result === 'error') {
            $('.alert-warning').html(resp.msg).fadeIn().delay(3000).fadeOut();
        }
    };




    /* Subscribe End
	-------------------------------------------------------------------*/













});

/* Document Ready function End
-------------------------------------------------------------------*/


/* Preloder 
-------------------------------------------------------------------*/
$(window).load(function () {
    "use strict";
    $("#loader").fadeOut();
    $("#preloader").delay(350).fadeOut("slow");
});
/* Preloder End
-------------------------------------------------------------------*/

