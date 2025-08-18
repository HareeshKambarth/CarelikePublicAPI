var menuLeft = document.getElementById('cbp-spmenu-s1'),
    showLeftPush = document.getElementById('showLeftPush'),
    body = document.body;

showLeftPush.onclick = function () {
    classie.toggle(this, 'active');
    classie.toggle(body, 'cbp-spmenu-push-toright');
    classie.toggle(menuLeft, 'cbp-spmenu-open');
    disableOther('showLeftPush');
};

function disableOther(button) {
    if (button !== 'showLeftPush') {
        classie.toggle(showLeftPush, 'disabled');
    }
}

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})

$(document).ready(function () {
    $("#morecompare").on("click", function () {
        if ($(".comparedata").height() == 261) {
            $(".comparedata").animate(
                { height: "auto" }, 500);
        }
        else if ($(".comparedata").height() == "auto") {
            $(".comparedata").animate({ height: "261px" }, 500);
        }
    });
});