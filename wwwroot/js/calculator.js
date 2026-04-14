// Tutoring total: depends on jQuery (loaded in _Layout.cshtml before this file).
$(function () {
    var $hours = $("#hours");
    var $hoursError = $("#hoursError");
    var $totalOutput = $("#totalOutput");

    // Hourly rate is read from the server-rendered readonly field.
    var rate = Number($("#hourlyRate").val());
    if (!Number.isFinite(rate) || rate <= 0) {
        rate = 45;
    }

    $("#calculateBtn").on("click", function () {
        $hoursError.text("");
        $totalOutput.val("");

        var rawInput = $.trim($hours.val());
        // Number() rejects trailing letters (e.g. "2abc"); parseFloat() would not.
        var hours = Number(rawInput);

        if (
            rawInput === "" ||
            !Number.isFinite(hours) ||
            hours <= 0
        ) {
            $hoursError.text("Enter a positive number of hours (decimals allowed).");
            return;
        }

        var totalCost = hours * rate;
        $totalOutput.val("$" + totalCost.toFixed(2));
    });
});
