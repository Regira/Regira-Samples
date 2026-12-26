import type { IConfig } from "@regira/modules/vue/entities"
import Entity from "../data/Entity"

// Relative to the axios baseURL, and must equal the server's [Route(...)] exactly — repeating the base here
// sends requests to /api/api/... See entities.setup → The URL contract.
const api = "/articles"

const config: IConfig = {
    id: Entity.name,
    key: "Article",
    isComplex: true,

    routePrefix: "articles",
    // the API gates both behind its named [Flags] ArticleIncludes; list rows show the list name + category chips
    baseQueryParams: { includes: ["Categories", "ShoppingList"] },
    initialQuery: {}, // route query for the GENERATED nav link ONLY — lost on refresh/deep-link. A default sortBy or includes belongs in baseQueryParams

    overviewTitle: "articles",
    detailsTitle: "article",
    description: "article.description",
    icon: "bi bi-bag-check",

    defaultPageSize: 25,

    api, // searchUrl defaults to api + "/search", every other *Url to `api`; keep only the ones you override
    searchUrl: api + "/search", // counted search endpoint (the default, spelled out) — the overview pages through it (every controller exposes /search)
}

export default config
