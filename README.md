## Program 7: Blog and Contact in WebAssembly

I kept the existing layout and login. The Blog list (`/blog`), post detail (`/blog/{id}`), and Contact (`/contact`) now use Interactive WebAssembly with prerendering on. The login and accounting pages still run on the server.

- `GET /api/blog` returns the post list.
- `GET /api/blog/{id}` returns one post, or 404 if it doesn't exist.
- `POST /api/contact` validates and saves a message to SQLite. Reading the saved messages still requires signing in.

The browser calls these endpoints through `Program7Client` and uses the data types in `Common/Program7Contracts.cs`. It doesn't access SQLite directly. The Blog pages show a loading message during prerendering and fetch after the browser becomes interactive using `OnAfterRenderAsync`. The post detail also checks the current ID so a different URL can load the right post. Contact enables the form after the first interactive render and only sends a request when the form is submitted.

To check it, open `/blog`, click the sample post, and try `/blog/999`. Then try an empty Contact form and a valid test message. Check for the success message and look for the saved message under Contact Submissions while signed in.

### AI use
I used ChatGPT to help draft the WebAssembly and API code and troubleshoot build errors. I added the changes to the project and tested them locally.