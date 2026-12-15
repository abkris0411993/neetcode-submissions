public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        
        
        
        int [] arr1=new int[26];
        int [] arr2=new int[26];
        
        
        for(int i=0;i<s1.Length;i++)
        {
            arr1[s1[i]-'a']++;
        }

        int left=0;
        for(int right=0;right<s2.Length;right++)
        {
            arr2[s2[right]-'a']++;

            while(right-left+1>s1.Length)
            {
                arr2[s2[left]-'a']--;
                left++;
            }

            if(right-left+1==s1.Length)
            {
                if (arr1.SequenceEqual(arr2))
                    return true;
            }
        }
        return false;

    }
}
