window.openInNewTab = function (url) {
    const newWindow = window.open(url, "_blank");
}

window.downloadFile = function (url, fileName) {
    const link = document.createElement("a");
    link.href = url;
    if (fileName) {
        link.download = fileName;
    }
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
