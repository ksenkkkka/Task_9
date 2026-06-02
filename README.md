# Task_9
Why must passwords not be stored as plain text?
Because if the database is leaked, anyone can immediately see users’ passwords and use them on other websites too.

Why is raw SHA-256 not a good choice for passwords?
SHA-256 is very fast, which makes brute-force attacks easier. Password hashing should be slow to make cracking harder.

Why do we use salt?
Salt adds random data to passwords before hashing, so even identical passwords produce different hashes.

What is the difference between salt and pepper?
Salt is stored in the database together with the password hash, while pepper is a secret value stored separately from the database.

What is the difference between authentication and authorization?
Authentication checks who the user is, while authorization checks what the user is allowed to do.

Why is hiding a link in a view not enough as security?
Because users can still manually access the URL. Real security must be checked on the server side.

Why can a "there is no such user" login message be a problem?
Because it helps attackers find valid usernames or emails in the system.
