# Blackbird.io Linear

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

Linear is a product development tool for planning and tracking issues, projects and cycles across teams. This Blackbird app lets you get, search, create and update Linear issues and read the comments on them.

## Before setting up

Before you can connect you need to make sure that:

- You have a Linear account with access to the workspace you want to automate.
- You have a personal API key. In Linear, open **Settings** > **Security & access** > **Personal API keys** and create a new key. The app can access everything this key can access.

## Connecting

1. Navigate to **Apps** and search for **Linear**.
2. Click **Add connection**.
3. Name your connection for future reference, e.g. 'My Linear workspace'.
4. Fill in the **API key** you created in Linear.
5. Click **Connect**.

## Actions

### Issues

- **Get issue** returns an issue's ID, identifier, URL, title, Markdown description, team, status, labels, parent issue, project, cycle, priority, due date, creation and update dates, and the assignee's and creator's ID, name and email. The **Issue ID** input accepts both the issue ID and its identifier, for example `ENG-123`.
- **Search issues** returns all issues that match every filter you set. Available filters: team, project, parent issue, statuses, labels (an issue matches when it has at least one of the selected labels), assignee, priority, title contains, created after/before, updated after/before and **Created in the last hours**. Leave all filters empty to return every issue in the workspace.
- **Create issue** creates an issue in the selected team. **Team ID** and **Title** are required. Optionally set a Markdown description, project, parent issue, labels, assignee, due date, priority, cycle and status. When no status is set, the team's default status is used.
- **Update issue** changes only the fields you fill in: status, assignee, due date, title, Markdown description, priority, parent issue, project or cycle. To remove a value, select the field in **Fields to clear** (assignee, due date, description, priority, parent issue, project or cycle). A field cannot have a new value and be cleared at the same time.

Priority values: `0` - No priority, `1` - Urgent, `2` - High, `3` - Medium, `4` - Low.

### Comments

- **Get comment** returns a comment's ID, Markdown body, issue ID and identifier, author ID, name and email, and creation and update dates. Select an **Issue ID** first to choose the comment from that issue's comments.
- **Search comments** returns the comments on an issue, optionally filtered by text contains, author and creation date. Use **Sort order** (newest first by default) and **Limit** to control the result. To get the latest matching comment, keep the newest first order and set **Limit** to `1`.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
