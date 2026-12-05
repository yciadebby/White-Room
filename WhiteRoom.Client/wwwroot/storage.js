window.whiteRoomStorage = {
    load: key => localStorage.getItem(key),
    save: (key, value) => localStorage.setItem(key, value),
    clear: key => localStorage.removeItem(key)
};
