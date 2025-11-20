$(document).ready(function () {
    // Auto-calculate Total Amount whenever Hours or Rate changes
    $("#hours, #rate").on("input keyup", function () {
        var hours = parseFloat($("#hours").val()) || 0;
        var rate = parseFloat($("#rate").val()) || 0;
        var total = (hours * rate).toFixed(2);

        $("#total").val(total);
    });

    // Optional: trigger once on page load in case values are pre-filled
    $("#hours, #rate").trigger("input");
});