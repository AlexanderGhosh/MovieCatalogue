using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace MovieApp.Web.Components
{
    public abstract class ScriptableComponent : ComponentBase, IAsyncDisposable
    {
        [Inject]
        private IJSRuntime JS { get; set; } = default!;

        protected IJSObjectReference Module = null!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var route = GetRouteFromComponent();
                if (route is not null)
                {
                    Module = await JS.InvokeAsync<IJSObjectReference>(
                        "import", route);
                }

                await OnJsInitializedAsync();
            }
            await base.OnAfterRenderAsync(firstRender);
        }

        protected virtual async Task OnJsInitializedAsync()
        {
            await Module!.InvokeVoidAsync("init");
        }

        public virtual async ValueTask DisposeAsync()
        {
            if (Module is not null)
            {
                try
                {
                    await Module.InvokeVoidAsync("dispose");
                    await Module.DisposeAsync();
                }
                catch (JSDisconnectedException)
                {
                    // Blazor Server circuit disconnected.
                }
            }
        }


        private string? GetRouteFromComponent()
        {
            var component = GetType();
            var name = component.Name;
            var ns = component.Namespace.TrimStart("MovieApp.Web.").ToString();
            ns = ns.Replace('.', '/');
            var route = $"./{ns}/{name}.razor.js";
            return route;
        }
    }
}
