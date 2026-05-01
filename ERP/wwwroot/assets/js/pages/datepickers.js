$(document).ready(function () {

    "use strict";
    // $(".flatpickr1").flatpickr({});

    $(".flatpickr1").flatpickr({
        dateFormat: "Y-m-d"
    });

    $(".flatpickr2").flatpickr({
        enableTime: true,
        dateFormat: "Y-m-d H:i",
    });
});