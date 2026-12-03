# Counts words in data.txt and prints the 5 most common.
from collections import Counter
with open("data.txt") as f:
    counts = Counter(f.read().split())
for word, n in counts.most_common(5):
    print(word, n)
