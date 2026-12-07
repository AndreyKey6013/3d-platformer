mergeInto(LibraryManager.library, {
  Relay_SetPointerCaptureEnabled: function (enabled) {
    Module.canvas.dispatchEvent(new CustomEvent("relaycapturemode", { detail: Boolean(enabled) }));
  },

  Relay_IsPointerCaptured: function () {
    return document.pointerLockElement === Module.canvas ? 1 : 0;
  }
});
