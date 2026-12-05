window.whiteRoomCamera = (() => {
    const streams = new Map();
    return {
        async start(elementId) {
            if (!navigator.mediaDevices?.getUserMedia) throw new Error('Camera preview is unavailable.');
            this.stop(elementId);
            const stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: false });
            const video = document.getElementById(elementId);
            if (!video) {
                stream.getTracks().forEach(track => track.stop());
                throw new Error('Camera preview element was not found.');
            }
            streams.set(elementId, stream);
            video.srcObject = stream;
            await video.play();
        },
        stop(elementId = 'camera-preview') {
            const stream = streams.get(elementId);
            if (stream) stream.getTracks().forEach(track => track.stop());
            streams.delete(elementId);
            const video = document.getElementById(elementId);
            if (video) video.srcObject = null;
        },
        stopAll() {
            for (const id of streams.keys()) this.stop(id);
        }
    };
})();
