window.formFocus = {
    focusSelector: function (selector) {
        const el = document.querySelector(selector);
        if (el)
            el.focus();
    }
};