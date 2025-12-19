
using SocialMediaApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;
using System.Xml.Linq;

namespace SocialMediaApp.Services
{
    public class PostService
    {
        private readonly string postsRoot = Path.Combine("data", "posts");
        private HistoryService historyService;


        public PostService(HistoryService historyService = null)
        {
            if (!Directory.Exists(postsRoot)) Directory.CreateDirectory(postsRoot);
            this.historyService = historyService; 
        }

        
        private int GetNextPostId()
        {
            var dirs = Directory.Exists(postsRoot) ? Directory.GetDirectories(postsRoot) : new string[0];
            int max = 0;
            foreach (var d in dirs)
            {
                var name = Path.GetFileName(d);
                if (int.TryParse(name, out int id) && id > max) max = id;
            }
            return max + 1;
        }


        public Post AddPost(string authorUserName, string caption, string[] sourceMediaPaths)
        {
            int id = GetNextPostId();
            string folder = Path.Combine(postsRoot, id.ToString());
            Directory.CreateDirectory(folder);

            string[] destFileNames = new string[0];
            if (sourceMediaPaths != null && sourceMediaPaths.Length > 0)
            {
                destFileNames = new string[sourceMediaPaths.Length];
                for (int i = 0; i < sourceMediaPaths.Length; i++)
                {
                    string src = sourceMediaPaths[i];
                    string fname = Path.GetFileName(src);
                    string dest = Path.Combine(folder, fname);
                    File.Copy(src, dest, true);
                    destFileNames[i] = fname;
                }
            }

            var post = new Post(id, authorUserName, caption, destFileNames);
            SavePost(post);
            return post;
        }

        public void SavePost(Post post)
        {
            string folder = Path.Combine(postsRoot, post.PostId.ToString());
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, "post.txt");
            File.WriteAllText(file, post.ToFileString());
        }


        public Post LoadPost(int postId)
        {
            string file = Path.Combine(postsRoot, postId.ToString(), "post.txt");
            if (!File.Exists(file)) return null;
            string content = File.ReadAllText(file);
            return Post.FromFileString(content);
        }


        public Queue<Post> LoadAllPostsQueue()
        {
            var q = new Queue<Post>();
            if (!Directory.Exists(postsRoot)) return q;
            var dirs = Directory.GetDirectories(postsRoot)
                        .Select(d => new { Path = d, Id = int.TryParse(Path.GetFileName(d), out int v) ? v : 0 })
                        .OrderBy(x => x.Id)
                        .ToArray();
            foreach (var d in dirs)
            {
                var file = Path.Combine(d.Path, "post.txt");
                if (!File.Exists(file)) continue;
                var content = File.ReadAllText(file);
                var post = Post.FromFileString(content);
                if (post != null) q.Enqueue(post);
            }
            return q;
        }


        public bool DeletePost(int postId)
        {
            string folder = Path.Combine(postsRoot, postId.ToString());
            if (!Directory.Exists(folder)) return false;

         
            string backupFolder = Path.Combine(postsRoot, "deleted_backup", postId.ToString());

            if (Directory.Exists(backupFolder))
                Directory.Delete(backupFolder, true);

            DirectoryCopy(folder, backupFolder, true);

            Directory.Delete(folder, true);
            return true;
        }


        private void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
        {
            var dir = new DirectoryInfo(sourceDirName);
            if (!dir.Exists) throw new DirectoryNotFoundException(sourceDirName);

            var dirs = dir.GetDirectories();
            Directory.CreateDirectory(destDirName);

            foreach (var file in dir.GetFiles())
            {
                string temppath = Path.Combine(destDirName, file.Name);
                file.CopyTo(temppath, true);
            }

            if (copySubDirs)
            {
                foreach (var subdir in dirs)
                {
                    string temppath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir.FullName, temppath, copySubDirs);
                }
            }
        }

        public bool LikePostWithHistory(int postId)
        {
            bool result = LikePost(postId);
            if (result) historyService.RecordLike(postId);
            return result;
        }

        public bool DeletePostWithHistory(int postId)
        {
            var post = LoadPost(postId);
            bool deleted = DeletePost(postId);

            if (deleted && post != null && historyService != null)
                historyService.RecordDelete(post);

            return deleted;
        }


        public Post ViewPost(int postId)
        {
            var post = LoadPost(postId);
            if (post != null)
                historyService.RecordView(postId);
            return post;
        }


        // Edit post caption or media (mediaPaths are full paths, will replace media)
        public bool EditPost(int postId, string newCaption, string[] newMediaSourcePaths = null)
        {
            var post = LoadPost(postId);
            if (post == null) return false;

            string folder = Path.Combine(postsRoot, postId.ToString());
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Replace media if user selected new media
            if (newMediaSourcePaths != null && newMediaSourcePaths.Length > 0)
            {
                // Delete old media safely
                foreach (var mediaFile in post.MediaFiles)
                {
                    string oldPath = Path.Combine(folder, mediaFile);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

                // Copy new media safely
                List<string> newFiles = new();

                foreach (string src in newMediaSourcePaths)
                {
                    if (File.Exists(src))
                    {
                        string fileName = Path.GetFileName(src);
                        string destPath = Path.Combine(folder, fileName);

                        File.Copy(src, destPath, true);
                        newFiles.Add(fileName);
                    }
                }

                if (newFiles.Count > 0)
                    post.MediaFiles = newFiles.ToArray();
            }

            // Update caption
            if (!string.IsNullOrWhiteSpace(newCaption))
                post.Caption = newCaption;

            SavePost(post);
            return true;
        }



        // Add comment
        public bool AddComment(int postId, Comment comment)
        {
            var post = LoadPost(postId);
            if (post == null)
            {
                Console.WriteLine("NULL post");
                return false;
            }
            else
            { 
                Console.WriteLine("NO NULL post");
            }
            post.Comments.Add(comment); // works now
            SavePost(post);
            return true;
        }

        // Like/unlike
        public bool LikePost(int postId)
        {
            var post = LoadPost(postId);
            if (post == null) return false;

            post.Likes++;
            SavePost(post);
            return true;
        }


        public void RestorePost(Post deletedPost)
        {
            if (deletedPost == null) return;

            string folder = Path.Combine(postsRoot, deletedPost.PostId.ToString());
            string backupFolder = Path.Combine(postsRoot, "deleted_backup", deletedPost.PostId.ToString());

            if (!Directory.Exists(backupFolder))
                return;

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            foreach (string media in deletedPost.MediaFiles)
            {
                string src = Path.Combine(backupFolder, media);
                string dest = Path.Combine(folder, media);

                if (File.Exists(src))
                    File.Copy(src, dest, true);
            }

            SavePost(deletedPost);
        }

        public void ReplaceMedia(Post post, string newMediaPath)
        {
            string postDir = Path.Combine("data", "posts", post.PostId.ToString());

            if (!Directory.Exists(postDir))
                Directory.CreateDirectory(postDir);

            // Stop WPF from locking the media file
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // Clean previous media safely
            foreach (var f in Directory.GetFiles(postDir))
            {
                try
                {
                    File.Delete(f);
                }
                catch
                {
                    // Force unlock and retry
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    File.Delete(f);
                }
            }

            // Copy new media
            string dest = Path.Combine(postDir, Path.GetFileName(newMediaPath));
            File.Copy(newMediaPath, dest, true);

            post.MediaFiles = new string[] { Path.GetFileName(newMediaPath) };
            SavePost(post);
        }


        public void UpdatePost(Post post)
        {
            SavePost(post); // overwrite
        }

        public void SetHistory(HistoryService history)
        {
            this.historyService = history;
        }



        public bool UnlikePost(int postId)
        {
            var post = LoadPost(postId);
            if (post == null) return false;

            if (post.Likes > 0)
                post.Likes--;

            SavePost(post);
            return true;
        }


        public IEnumerable<Post> SearchPosts(string keyword)
        {
            var q = LoadAllPostsQueue();
            var list = q.Where(p => p.Caption != null && p.Caption.IndexOf(keyword ?? "", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            return list;
        }






        private int ComparePosts(Post a, Post b, string option)
        {
            switch (option)
            {
                case "Default (FIFO)":
                    return b.CreatedAt.CompareTo(a.CreatedAt);
                case "Newest":
                    return b.CreatedAt.CompareTo(a.CreatedAt);

                case "Oldest":
                    return a.CreatedAt.CompareTo(b.CreatedAt);

                case "MostLiked":
                    return b.Likes.CompareTo(a.Likes);
            }

            return 0;
        }


        private List<Post> MergeSort(List<Post> list, string option)
        {
            if (list.Count <= 1)
                return list;

            int mid = list.Count / 2;

            var left = MergeSort(list.GetRange(0, mid), option);
            var right = MergeSort(list.GetRange(mid, list.Count - mid), option);

            return Merge(left, right, option);
        }

        private List<Post> Merge(List<Post> left, List<Post> right, string option)
        {
            List<Post> result = new List<Post>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (ComparePosts(left[i], right[j], option) <= 0)
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }

            while (i < left.Count)
                result.Add(left[i++]);

            while (j < right.Count)
                result.Add(right[j++]);

            return result;
        }


        public IEnumerable<Post> SortPosts(string option)
        {
            var list = LoadAllPostsQueue().ToList();
            if (list.Count <= 1)
                return list;

            return MergeSort(list, option);
        }


    }
}