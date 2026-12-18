mergeInto(LibraryManager.library, {
  FlushFarm: function() {
    FS.syncfs(false, function(error) {
      if (error) console.error("Save sync failed", error);
    });
  }
});
