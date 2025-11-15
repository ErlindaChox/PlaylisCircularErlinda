using System;
using System.Collections.Generic;
using System.Text.Json;

public class Playlist
{
    private SongNode head;
    private SongNode current;
    private int count;

    public void AddLast(Song song)
    {
        var node = new SongNode(song);

        if (head == null)
        {
            head = node;
            node.Next = node;
            node.Prev = node;
            current = node;
        }
        else
        {
            var tail = head.Prev;

            tail.Next = node;
            node.Prev = tail;

            node.Next = head;
            head.Prev = node;
        }

        count++;
    }

    public bool RemoveById(Guid id)
    {
        if (head == null) return false;

        var node = head;

        for (int i = 0; i < count; i++)
        {
            if (node.Data.Id == id)
            {
                if (count == 1)
                {
                    head = null;
                    current = null;
                }
                else
                {
                    node.Prev.Next = node.Next;
                    node.Next.Prev = node.Prev;

                    if (node == head)
                        head = node.Next;

                    if (node == current)
                        current = node.Next;
                }

                count--;
                return true;
            }

            node = node.Next;
        }

        return false;
    }

    public Song Next()
    {
        if (current == null) return null;
        current = current.Next;
        return current.Data;
    }

    public Song Prev()
    {
        if (current == null) return null;
        current = current.Prev;
        return current.Data;
    }

    public void Shuffle(int seed)
    {
        if (count <= 1 || head == null) return;

        var nodes = new List<SongNode>(count);
        var node = head;

        for (int i = 0; i < count; i++)
        {
            nodes.Add(node);
            node = node.Next;
        }

        var rng = new Random(seed);

        for (int i = nodes.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (nodes[i], nodes[j]) = (nodes[j], nodes[i]);
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            int next = (i + 1) % nodes.Count;
            int prev = (i - 1 + nodes.Count) % nodes.Count;

            nodes[i].Next = nodes[next];
            nodes[i].Prev = nodes[prev];
        }

        head = nodes[0];
        current = head;
    }

    public List<string> GetTitlesInOrder()
    {
        var list = new List<string>();
        if (head == null) return list;

        var node = head;

        for (int i = 0; i < count; i++)
        {
            list.Add(node.Data.Title);
            node = node.Next;
        }

        return list;
    }

    public string ExportTitlesToJson()
    {
        return JsonSerializer.Serialize(
            GetTitlesInOrder(),
            new JsonSerializerOptions { WriteIndented = true }
        );
    }
}
