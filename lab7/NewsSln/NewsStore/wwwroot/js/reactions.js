const connection = new signalR.HubConnectionBuilder()
    .withUrl("/reactionsHub")
    .build();

connection.on("ReceiveReactionUpdate", function (articleId, newReactionCount) {
    const reactionSpan = document.getElementById(`reaction-count-${articleId}`);
    if (reactionSpan) {
        reactionSpan.innerText = newReactionCount;
    }
});

connection.start().catch(function (err) {
    return console.error(err.toString());
});

function addReaction(articleId) {
    connection.invoke("AddReaction", articleId).catch(function (err) {
        return console.error(err.toString());
    });
}
