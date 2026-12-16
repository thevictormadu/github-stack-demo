# Import campaign links

Send up to 25 destinations in a single request.

```http
POST /urls/batch HTTP/1.1
Content-Type: application/json

{"urls":["https://example.org/spring","/unfinished","https://example.org/summer"]}
```

Read each result by its zero-based index. Save the returned link for successful rows, then correct and resubmit only the rows with an error. Retrying the entire request creates fresh links for rows that already succeeded.
