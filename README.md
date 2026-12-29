# PixelNet

My simple attempt to learn more about Asp.Net and other Web tools.


## Notes
Can seperate potential testing from Web
Client Server split with two different projects and some shared code / datastructures
Program.cs is startup code
http file to test API
MapGet etc does a lot of "magic". Nicely maps the db registered and wraps into correct response if we just return directly (serialized to json if necessary)
Sending object or part of it back on Post is REST convention (see Results.Created)