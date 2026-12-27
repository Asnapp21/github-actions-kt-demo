# KT Speaker Notes - Zero-Touch Production Releases

Speaker notes for each slide.

## Slide 1

Hello everyone, and thank you for joining.

Today I will walk through how we can automate our production releases, which are currently done by hand.

I recently finished the course "GitHub Actions: The Complete Guide". Instead of only telling you what I learned, I built a small working demo for our own stack: .NET 8, jQuery, PostgreSQL, and IIS on Windows EC2.

## Slide 2

Here is what we will cover.

First, how we release today, and why it is risky.

Second, why GitHub Actions is a good fit for us, and what the new setup would look like.

Third, the main ideas you need to read a workflow file, and how the build and packaging work.

Fourth, the safety controls and what happens on the server.

Then a live demo.

Finally, a short summary and how we roll back.

## Slide 3

Let's start with how a release works today. It has three manual steps.

Step one: we build the application on a local machine, using Visual Studio, and publish it to a local folder.

Step two: we open pgAdmin on a local machine, connect directly to the production database, and run the SQL scripts by hand. We have to remember the right order, and which scripts were already run.

Step three: we connect to the production Windows server using Remote Desktop. We stop IIS, copy the new DLLs and the JS and jQuery files over the old ones, and start IIS again. Then we check manually that the site works.

Everything in this process depends on one person, one machine, and that person's memory. It works today because we are careful, not because the process itself has safeguards.

## Slide 4

This way of working has four main risks.

First, security. Production database credentials sit on a laptop, and people connect to production servers directly. If a laptop is lost or infected, production is exposed.

Second, locked DLLs. If IIS or the app pool is not fully stopped, files cannot be replaced. Sometimes only half of the files are updated, and the site ends up broken.

Third, human error. It is easy to run the wrong script, run scripts in the wrong order, copy the wrong folder, or even connect to the wrong database. pgAdmin has no undo button.

Fourth, no audit trail. If something breaks on Monday, we cannot easily say who deployed what on Friday, or which version is live right now.

In short, our change control currently depends on individual memory and manual steps.

## Slide 5

So why GitHub Actions?

Because it fits what we already use.

Our code is already in GitHub, so there is nothing new to set up for triggers, history, or permissions.

It has Windows machines with the .NET SDK and PowerShell already installed, which is exactly what we need.

It has built-in approval gates, so a person must say yes before anything reaches production.

It can log in to AWS without storing any AWS keys, using short-lived tokens.

Every run, every log, and every approval is recorded for us.

And the whole pipeline is a text file in the repository, so it can be reviewed and versioned like any other code.

One thing to confirm before we start: some features, like required reviewers, depend on our GitHub plan.

## Slide 6

This is the proposed setup. It reads from left to right.

A release starts in GitHub Actions. It builds the code, runs checks, and packages everything into one download.

Then it stops at the approval gate. A named person must approve before production is touched.

After approval, the workflow logs in to AWS using short-lived access, with no stored keys. It uploads the package to S3, reads the database connection string from Secrets Manager, and uses AWS Systems Manager, or SSM, to run a script on the server.

That means nobody needs Remote Desktop, and nobody needs pgAdmin against production.

On the server, the script does two things in a fixed order. First, DbUp applies any new database scripts. Only if that works, it backs up the site and swaps in the new DLLs and JS files in IIS.

In today's demo, the AWS part is simulated, but the flow is exactly this.

## Slide 7

To read any workflow file, you only need four ideas.

"on" says when the workflow runs. In our demo it is a manual Run workflow button. Later it could be a push to the main branch or a tag.

"jobs" are the units of work. Each job runs on its own fresh machine.

"runs-on" says which machine to use. We use windows-latest, because we are a .NET and IIS team.

And "needs" sets the order. Our deploy job needs the build job, so deployment can never start if the build fails.

Because each job runs on a separate machine, they cannot share files directly. That is why we pass the build between them as an artifact, which is the next slide.

## Slide 8

The first job builds and packages the application.

It checks out the code and sets up .NET 8. Then it runs dotnet publish for the web app. That output includes our dashboard.js file. It runs dotnet publish again for PortalDbUp, which carries the SQL script, 001_AddAuditColumns.sql.

Next, Compress-Archive turns each output into a zip file, and the upload-artifact action stores them.

The key point is that we build once, and we deploy exactly what we built. This avoids differences between machines, and there is no rebuilding on the server.

You can also download the artifact from the run page to see exactly what was shipped. A check step even fails the build if dashboard.js or the SQL script is missing.

## Slide 9

This slide covers production safety.

On the left, the approval gate. Just one line, environment: production, makes the deploy job wait. Nothing continues until a named reviewer clicks Approve in GitHub. We can limit who may approve, and the approval, with the name, time, and comment, is recorded.

On the right, how we access AWS. With OpenID Connect, GitHub proves who it is, and AWS gives back temporary access for one specific role. There are no long-lived AWS keys stored in GitHub, so there is nothing to leak.

The database password stays in AWS Secrets Manager. It is read only at run time, and it is hidden in the logs.

The result: building and deploying are separate permissions, and no single person holds the production credentials.

## Slide 10

Now let's look at what runs on the server. This replaces Remote Desktop and pgAdmin.

Step one: pull the package from S3.

Step two: run DbUp. DbUp remembers which scripts have already run, so each script runs only once, in order. If DbUp fails, the script stops right there. IIS is not touched, and the old site keeps working.

Step three: stop the app pool, so the DLLs are no longer locked.

Step four: back up the current site into a zip file with a timestamp.

Step five: copy in the new DLLs and JS files.

Step six: start the app pool again, and run a quick health check.

We do the database first and the app second on purpose. If the app step ever fails, the old app should still work with the new database, so we write our database changes to be backward compatible.

## Slide 11

Now we will switch to GitHub and run this.

Step one. We open the Actions tab, select our workflow, and click Run workflow.

Step two. The build job runs first. When it finishes, you can see the artifact, portal-release, with the two zip files. This is exactly what will be deployed.

Step three. Now look at the deploy job. It shows Waiting, and it has not started. This step cannot be skipped. We click Review deployments, select production, add a comment, and click Approve and deploy.

Step four. Now we can read the logs. First the AWS login, then the upload to S3, then the secret lookup, where the values are hidden. Then DbUp runs our SQL script. After that, IIS is stopped, the site is backed up, the new files are swapped in, and IIS is started again.

Step five. Finally, the summary page shows the result, and GitHub keeps a record of who approved this release.

As a reminder, the AWS and IIS steps here are simulated. The build, the zip files, the artifact, and the approval are all real.

## Slide 12

Let me wrap up.

The benefits: releases are the same every time, nobody keeps production passwords on a laptop, there is a built-in approval step, every release is recorded, and there are fewer locked-DLL issues. Also, any team member can run a release.

For rollback: before every swap we already create a timestamped backup. To roll back, we restore that backup and restart the app pool, and the same pipeline can do this for us. Database scripts only move forward, so we write them to be backward compatible, and for risky changes we prepare a fix script in advance.

Thank you. Are there any questions?

