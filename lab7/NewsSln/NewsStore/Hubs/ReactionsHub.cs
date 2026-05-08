using Microsoft.AspNetCore.SignalR;
using NewsStore.Models;
using System.Threading.Tasks;

namespace NewsStore.Hubs
{
    public class ReactionsHub : Hub
    {
        private readonly INewsRepository _repository;

        public ReactionsHub(INewsRepository repository)
        {
            _repository = repository;
        }

        public async Task AddReaction(long articleId)
        {
            var article = _repository.Articles.FirstOrDefault(a => a.ArticleID == articleId);
            if (article != null)
            {
                article.Reactions++;
                _repository.SaveArticle(article);

                await Clients.All.SendAsync("ReceiveReactionUpdate", articleId, article.Reactions);
            }
        }
    }
}
