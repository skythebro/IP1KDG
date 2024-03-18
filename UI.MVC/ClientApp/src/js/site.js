import 'bootstrap-icons/font/bootstrap-icons.css';
import '@popperjs/core';
import * as bootstrap from 'bootstrap'



import 'jquery'
import 'jquery-validation'
import 'jquery-validation-unobtrusive'

// Custom CSS imports
import '../css/site.css';
import '../css/Flow.scss';
import '../css/UserFlow.scss';
import '../css/Privacy.scss'




// this is here to be able to submit the multiplechoice form with the enter key
document.addEventListener("DOMContentLoaded", function() {
    var form = document.querySelector('.form-check');

    document.addEventListener("keydown", function(event) {
        if (event.key === "Enter") {
            form.submit();
        }
    });
});