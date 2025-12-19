using SocialMediaApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SocialMediaApp.Services
{
    public class HistoryService
    {
        private readonly Stack<HistoryAction> historyStack = new();
        private readonly string historyFile;
        private readonly PostService postService;

        public HistoryService(PostService postService)
        {
            this.postService = postService;

            string dataDir = "data";
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            historyFile = Path.Combine(dataDir, "history.txt");

            if (!File.Exists(historyFile))
                File.WriteAllText(historyFile, "");

            // LOAD HISTORY
            var lines = File.ReadAllLines(historyFile);
            foreach (var line in lines)
            {
                var a = HistoryAction.FromFileString(line);
                if (a != null)
                    historyStack.Push(a);
            }
        }

        // SAVE HISTORY BACK TO FILE
        private void SaveHistory()
        {
            File.WriteAllLines(historyFile,
                historyStack.Reverse().Select(a => a.ToFileString()));
        }

        // RECORD VIEW
        public void RecordView(int postId)
        {
            historyStack.Push(new HistoryAction("ViewPost", postId));
            SaveHistory();
        }

        public void RecordLike(int postId)
        {
            historyStack.Push(new HistoryAction("LikePost", postId));
            SaveHistory();
        }

  
        public void RecordDelete(Post deletedPost)
        {
            historyStack.Push(new HistoryAction("DeletePost", deletedPost.PostId, deletedPost));
            SaveHistory();
        }

     
        public void UndoLastAction()
        {
            if (historyStack.Count == 0)
                return;

            var action = historyStack.Pop();
            if (action == null)
                return;

         
            if (action.ActionType == "LikePost" && action.PostId != null)
            {
                postService.UnlikePost(action.PostId.Value);
            }

           
            if (action.ActionType == "DeletePost" && action.DeletedPostBackup != null)
            {
                postService.RestorePost(action.DeletedPostBackup);
            }

            
          
            SaveHistory();
        }

        public List<HistoryAction> GetAllHistory() =>
            historyStack.Reverse().ToList();
    }
}
