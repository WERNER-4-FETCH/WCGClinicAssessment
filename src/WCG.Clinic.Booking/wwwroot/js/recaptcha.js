window.clinicRecaptcha = {
  ready: function () {
    return new Promise(function (resolve, reject) {
      var attempts = 0;
      var timer = setInterval(function () {
        attempts++;
        if (window.grecaptcha && typeof grecaptcha.render === "function") {
          clearInterval(timer);
          grecaptcha.ready(function () {
            resolve();
          });
        } else if (attempts > 50) {
          clearInterval(timer);
          reject(new Error("reCAPTCHA failed to load."));
        }
      }, 100);
    });
  },
  render: function (elementId, siteKey) {
    // Compact is Google's supported narrow-screen size (~164px). Normal stays on desktop.
    var size = window.matchMedia("(max-width: 600px)").matches ? "compact" : "normal";
    return grecaptcha.render(elementId, {
      sitekey: siteKey,
      size: size
    });
  },
  getResponse: function (widgetId) {
    return grecaptcha.getResponse(widgetId);
  },
  reset: function (widgetId) {
    grecaptcha.reset(widgetId);
  }
};
