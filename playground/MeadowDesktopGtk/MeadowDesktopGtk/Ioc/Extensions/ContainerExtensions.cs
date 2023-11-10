using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.MinIoC;

namespace MeadowDesktopGtk.Ioc.Extensions;

internal static class ContainerExtensions
{
    public static Container.IRegisteredType Register<TInterface>(
        this Container container,
        Func<object> factory
    ) => container.Register<TInterface>((_) => factory());

    public static Container.IRegisteredType Register<TInterface>(
        this Container container,
        Func<IServiceProvider, object> factory
    ) => container.Register(typeof(TInterface), () => factory(container));

    public static Container.IRegisteredType Register<TInterface>(
        this Container container,
        object value
    ) => container.Register<TInterface>(() => value);

    /**
     * Registers configuration for TOption as injectable IOptions type.
     * <param name="configSectionKey">The hierarchical key for the section to register.
     * This string consists of section keys separated by colons.</param>
     */
    public static Container RegisterOption<TOption>(this Container container, string? configSectionKey = null)
        where TOption : class
    {
        container.Register<IOptions<TOption>>(services =>
        {
            configSectionKey = string.IsNullOrWhiteSpace(configSectionKey)
                ? typeof(TOption).Name
                : configSectionKey;

            var configValue = services
                .GetRequiredService<IConfiguration>()
                .GetRequiredSection(configSectionKey)
                .Get<TOption>();

            if (configValue == null)
            {
                throw new KeyNotFoundException($"Unable to find configuration for section key {configSectionKey}");
            }

            return Options.Create(configValue);
        }).AsSingleton();
        return container;
    }
}