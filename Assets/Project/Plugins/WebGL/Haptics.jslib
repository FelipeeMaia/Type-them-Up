mergeInto(LibraryManager.library, {
  TypemUpVibrate: function (milliseconds) {
    if (navigator.vibrate) navigator.vibrate(milliseconds);
  }
});
