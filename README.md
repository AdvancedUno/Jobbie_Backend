# Jobbie_Backend
Jobbie is an online job board part of the Denison CS Summer Program. Jobbie is split into two pieces, a backend (this repo), and a frontend (Here: https://github.com/AdvancedUno/Jobbie_Frontend) The frontend comprises the actual user interface, i.e the website the job board is accessed on. The frontend utilizes the backend for operations such as updating the database where jobs are stored or logging in.

## Architecture
In the same way a program is modularized into classes, functions, or what have you, the backend of Jobbie is split into microservices. Each microservice can be thought of as its own indepent program. Each microservice is contained within a folder at the root of this repository. For instance, the microservice that handles posting and readings jobs from the database is contained `./JobService`. If we take a look at the contents of `./JobService/` we see:
```
src/
JobService.Tests/
docker-compose.yml
k8s/
JobService.sln
```

The top level files of every microservice are the same, here is a brief overview of each, with more explanation given later:

- The `src/` folder is of course the actual code of the microservice.
- The `JobService.Tests/` folder contains the tests for the source code. Testing is a standard software development practice that most of us have not encountered. Testing is given a thorough run down later.
- `docker-compose.yml` is a file to do with docker.
- `k8s/` is a folder to do with kubernetes.
- Don't worry about `JobService.sln`, it's simply meta information used when running tests. You shouldn't ever have to modify it.

### Kubernetes and Docker
The following two videos give an overview of Kubernetes and Docker:

Kubernetes in 100 seconds: https://www.youtube.com/watch?v=PziYflu8cB8

Docker in 100 seconds: https://www.youtube.com/watch?v=Gjnup-PuquQ

Kubernetes and Docker are solutions to the deployment of code. Unlike in our classes where we can simply click run in our IDE and we see some output on the terminal, Jobbie and similar softwares are much more complicated.

For one, the code in this repo isn't meant to run on your machine, it's meant to run on servers and this poses a number of problems. For example, how do we ensure the dependencies of your code are also on the server? A simple example is a python program. If you write a python program, you of course have to have python installed to run the program. It runs fine on your computer but if you try putting it on a server it won't run because python isn't installed. Now, it is trivial to install python on the server but imagine a program of a venerable size that has tens or hundreds of depencies, installing manually isn't feasible.

Another problem is the issue of scaling. Imagine that Jobbie gets a surge of activity on the weekends when people are free to job hunt. We would want extra servers during that time.

Docker helps with the actual *execution* of the program like installing dependencies and Kubernetes (also referred to as k8s), helps programs to automatically scale and live on the servers. Every microservice will have a `docker-compose.yml` in its folder describing what it needs to be run and a `k8s/` folder describing how it will scale.

### Testing
Standard software development is to write automated tests for the software you create. Mentally, there's two sets of code that are evolving in tandem. The actual source code and a set of tests making sure the source code works. Writing tests along with the source code is a disciplined approach to coding that vastly improves confidence and efficiency. As an example, lets say you majorly refactor 1000 lines of code to be faster. With proper tests in place all it takes is to run *one* test command and you have confidence your code works. Testing also increases velocity on teams of people. With Jobbie itself, tests are set up to run automatically whenever new code is added to the repo. Meaning no-one can push code that breaks already existing feature. Every service should include a suite of tests.

## Contributing
When contributing the follow this process:
- Fork `Jobbie_Backend` with the button on github. This creates your own copy of Jobbie, letting you go crazy and code without messing up the main repo. Make sure to uncheck "copy main branch only".

- Then clone your fork, so that its on your computer locally. here's how to do it from the command line (or alternatively use your choice of git ui):
```
git clone https://github.com/Joel-Singh/Jobbie_Backend.git
```
Obviously replace `Joel-Singh` with your github handle.

- Once cloned on your machine, create a branch off of `dev` named with the feature you intend to create. For instance, I made the branch "creating-documentation" for this document like so:
```
# Make sure your working directory is Jobbie!
git checkout -b creating-documentation dev
```
Note that the above command also automatically switches to the newly created branch.

- Now, go wild and make commits implementing your intended feature.

- Once done, navigate once more to github and create a pull request to `dev` on the original repo, `AdvancedUno/Jobbie_Backend`. Make sure to specifically select `dev` as Github will default to `main`.

- A pull request will allow others to review your code. Once reviewed, Ritika or EunHo will merge your code.

- Congratulations! You contributed to Jobbie.

## Running Tests Locally 
For every language there are testing "frameworks" that help facilitate writing and running tests. For Jobbie, [xUnit](https://xunit.net/) is used. You will also have to install the Microsoft .NET software framework here: https://dotnet.microsoft.com/en-us/download. Make sure to install version 8.0, NOT 9.0. The tests only run on 8.0.

TODO: Not sure how well this translates to ~~Windows~~ (Ben tested) or ~~MacOS~~ (Jenny tested) and can't test as I only have a linux computer.

Once .NET is installed you can start running the tests. Every microservice has its own suite of tests and each can be run with `dotnet test` while in the microservice's directory. For instance, on my linux machine where I have Jobbie_Backend cloned to ~/repos/Jobbie_Backend/, here is what it looks like to run the AdminService tests:

```
[apple@nixos:~]$ cd ~/repos/Jobbie_Backend/

[apple@nixos:~/repos/Jobbie_Backend]$ ls
AdminService        JobService ListingService README.md
docker-compose.yml k8s         overlays        scripts

[apple@nixos:~/repos/Jobbie_Backend]$ cd AdminService/

[apple@nixos:~/repos/Jobbie_Backend/AdminService]$ dotnet test
# ... stripped the beginning output for brevity

Passed! - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 44 ms - AdminApiService.Tests.dll (net8.0)

Passed! - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 31 ms - AdminGrpcService.Tests.dll (net8.0)
```

xUnit also contains documentation to run tests directly in various editors: https://xunit.net/docs/getting-started/v3/cmdline

Note that ListingService does not contain tests.

Note that tests for AdminService are only in the `dev` branch, so make sure you are on the `dev` branch when running tests. You can use `git branch` to see which branch you are on. If it shows `main`, you can switch to `dev` by running `git switch dev` before running `dotnet test`.
