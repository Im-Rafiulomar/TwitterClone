using TwitterClone.Domain.Entities;

namespace Twitter.Test {
    public class Class10Test {
        public void Run() {
            var tweet = new Tweet("This is my first tweet!"); // we already know which  constructor will used in compile time

            tweet.AddContent("This is 2nd tweet");

            ILikeable likeableTweet = new Tweet("This is another tweet!"); // upcasting
            likeableTweet.CanbeLiked();

            var maxTweetLength = Tweet.MaxContentLength;
            Console.WriteLine(maxTweetLength);
        }
    }
}
