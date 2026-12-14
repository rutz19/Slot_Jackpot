mergeInto(LibraryManager.library, {
  JackpotAnnounce: function (message) {
    var status = document.getElementById('game-status');
    if (status) status.textContent = UTF8ToString(message);
  }
});
