# Why

If you implement interfaces of Nuget packages. You might get compile errors when those packages are updated.
With the help of source generators you could auto-implement the interfaces at compile-time.
This might seem like a small time gain, in comparison to manual implementation.
But removing this one manual step allows for larger automatizations to take place.

Imagine you use an automated dependency updater, like [renovate](https://docs.renovatebot.com/modules/manager/nuget/).
And you configure renovate to auto-merge nuget package updates for api contracts in a microservice solution.
After a contract updates, the build pipeline usually fails, and manual intervention is needed.
But with source generators you can get rid of this manual step, and truly automate your contract updates.

Note: This doesn't work for polyglot solutions, unless you use transpilers to transform your contracts to other languages. 