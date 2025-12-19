using System;

namespace SocialMediaApp.Models
{
    public class FriendNode
    {
        public User Friend { get; set; }
        public FriendNode Next { get; set; }

        public FriendNode(User user)
        {
            Friend = user;
        }
    }

    public class FriendLinkedList
    {
        public FriendNode Head { get; set; }

        public void Add(User user)
        {
            if (Search(user.UserName) != null) return; // prevent duplicates
            var newNode = new FriendNode(user);
            if (Head == null) { Head = newNode; return; }

            var current = Head;
            while (current.Next != null) current = current.Next;
            current.Next = newNode;
        }

        public void Remove(int id)
        {
            if (Head == null) return;
            if (Head.Friend.Id == id) { Head = Head.Next; return; }

            var current = Head;
            while (current.Next != null)
            {
                if (current.Next.Friend.Id == id)
                {
                    current.Next = current.Next.Next;
                    return;
                }
                current = current.Next;
            }
        }

        public User Search(string query)
        {
            var current = Head;
            while (current != null)
            {
                if (current.Friend.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    current.Friend.UserName.Contains(query, StringComparison.OrdinalIgnoreCase))
                    return current.Friend;
                current = current.Next;
            }
            return null;
        }

        public void Sort()
        {
            if (Head == null || Head.Next == null) return;

            bool swapped;
            do
            {
                swapped = false;
                var current = Head;
                while (current.Next != null)
                {
                    if (string.Compare(current.Friend.FullName, current.Next.Friend.FullName, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        var temp = current.Friend;
                        current.Friend = current.Next.Friend;
                        current.Next.Friend = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }
    }
}
