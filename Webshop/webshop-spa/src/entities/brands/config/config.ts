import type { IConfig } from "@regira/modules/vue/entities"
import Entity from "../data/Entity"

// Relative to the axios baseURL, and must equal the server's [Route(...)] exactly — repeating the base here
// sends requests to /api/api/... See entities.setup → The URL contract.
const api = "/brands"

const config: IConfig = {
    id: Entity.name,
    key: "Brand",
    isComplex: false, // create/edit on a Details PAGE (default). Set false ONLY for a very basic entity — a few scalar
    //                  fields, no relations/tabs — that is fine to edit in a modal (FormModalButton). See entities.card → page vs modal.
    // canWrite: () => useAccess().canWrite("Brand"), // false hides New/Edit/Delete for the signed-in user — entities.patterns → Permission-gated UI

    routePrefix: "admin/brands", // TODO: URL path segment
    baseQueryParams: {},
    initialQuery: {}, // route query for the GENERATED nav link ONLY — lost on refresh/deep-link. A default sortBy or includes belongs in baseQueryParams

    overviewTitle: "brands", // camelCase i18n keys (multi-word → e.g. shoppingLists / shoppingList) — add matching entries to public/data/translations.json, or the nav renders the raw key
    detailsTitle: "brand",
    description: "brand.description",
    icon: "bi bi-award",

    defaultPageSize: 25,

    api, // searchUrl defaults to api + "/search", every other *Url to `api`; keep only the ones you override
    searchUrl: api + "/search", // counted search endpoint (the default, spelled out) — the overview pages through it (every controller exposes /search)
}

export default config
