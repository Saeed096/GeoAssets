// Warns before the idle session ends (T-07; F-13.AC-04; NDS Session Timeout, design-system/ui-shell/session-timeout.md).
// The server decides: this script only shows the NDS warning, renews the session while the user works, and opens the
// "session ended" page. The times come from the server in data-timeout and data-warn (seconds).
(() => {
  "use strict";
  const { timeout, warn } = document.currentScript.dataset;

  document.addEventListener("nds:session:extend", async () => {
    const token = document.querySelector("#sign-out-form [name='__RequestVerificationToken']").value;
    let response;
    try {
      response = await fetch("/session/keep-alive", { method: "POST", headers: { RequestVerificationToken: token } });
    } catch {
      return; // No network: the next activity tries again.
    }
    // The session is gone: signed out in another tab, or the account was changed.
    if (response.status === 401) location.replace("/sign-in");
  });

  document.addEventListener("nds:session:end", (event) => {
    event.preventDefault();
    location.replace("/session-ended");
  });

  NDS.SessionTimeout.init({ timeout: Number(timeout), warn: Number(warn), key: "geoassets" });
})();
