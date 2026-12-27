// dashboard.js - sample jQuery dashboard script (deployed by copying to the IIS site folder)
$(function () {
    var version = "1.0.0";
    $("#refreshBtn").on("click", function () {
        $("#status").text("Refreshed at " + new Date().toLocaleTimeString());
    });
    console.log("Portal dashboard v" + version + " loaded");
});
